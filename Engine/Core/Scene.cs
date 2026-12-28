using Engine.Physics;
using Engine.Rendering;
using System.Numerics;
using nkast.Aether.Physics2D.Dynamics;
using PhysicsVector2 = nkast.Aether.Physics2D.Common.Vector2;
using Engine.Input;

namespace Engine.Core;

class Scene
{
    private const float FixedDeltaTime = 1f / 60f;

    private readonly List<GameObject> _gameObjects = new();
    private readonly List<GameObject> _pendingAdd = new();

    private readonly record struct QueuedCollision(
        RigidBody2D Receiver,
        Collision2D Data,
        bool IsTrigger,
        bool IsEnter
    );

    private readonly List<(Component Component, int Sequence)> _renderBuffer = new();

    private readonly List<QueuedCollision> _collisionQueue = new();

    private float _physicsAccumulator;

    public World PhysicsWorld {get;}
    public TextureCache Textures {get;}
    public IInput Input {get;}
    public bool ShowHitboxes {get; set;} = false;

    public Scene(IInput input, TextureCache textures, float gravityY = 9.81f)
    {
        Input = input;
        Textures = textures;
        PhysicsWorld = new World(new PhysicsVector2(0f, gravityY));
    }

    public GameObject CreateGameObject(string name, Vector2? position = null, Transform? parent = null)
    {
        var gameObject = new GameObject(this, name);
        gameObject.Transform = gameObject.AddComponent<Transform>();

        if(parent != null)
            gameObject.Transform.SetParent(parent);
        
        if (position.HasValue)
        {
            if (parent != null) gameObject.Transform.LocalPosition = position.Value;
            else gameObject.Transform.Position = position.Value;
        }

        _pendingAdd.Add(gameObject);
        return gameObject;
    }

    public void Update(float deltaTime)
    {
        if (_pendingAdd.Count > 0)
        {
            _gameObjects.AddRange(_pendingAdd);
            _pendingAdd.Clear();
        }

        foreach (var gameObject in _gameObjects)
            gameObject.Update(deltaTime);
        
        StepPhysics(deltaTime);

        _gameObjects.RemoveAll(gameObject => gameObject.IsDestroyed);
    }

    public bool Raycast (
        Vector2 start,
        Vector2 end,
        out RaycastHit2D hit,
        RigidBody2D? ignoreBody = null,
        bool ignoreTriggers = true,
        CollisionLayer layerMask = CollisionLayer.All
    )
    {
        if (Vector2.DistanceSquared(start, end) < 1e-8f)
        {
            hit = default;
            return false;
        }

        RaycastHit2D? closest = null;
        float closestFraction = float.MaxValue;

        var p1 = new PhysicsVector2(start.X, start.Y);
        var p2 = new PhysicsVector2(end.X, end.Y);

        PhysicsWorld.RayCast((fixture, point, normal, fraction) =>
        {
            if (ignoreTriggers && fixture.IsSensor)
                return -1f;
            
            if (fixture.Body.Tag is not RigidBody2D rb)
                return -1f;
            
            if (rb == ignoreBody || rb.Owner.IsDestroyed || !rb.Owner.IsActiveHierarchy)
                return -1f;
            if ((rb.Layer & layerMask) == 0)
                return -1f;
            
            if (fraction < closestFraction)
            {
                closestFraction = fraction;
                closest = new RaycastHit2D(
                    rb.Owner,
                    rb,
                    new Vector2(point.X, point.Y),
                    new Vector2(normal.X, normal.Y),
                    fraction
                );
            }

            return fraction;
        }, p1, p2);

        if (closest.HasValue)
        {
            hit = closest.Value;
            return true;
        }

        hit = default;
        return false;
    }

    public void Render(IRenderer renderer)
    {
        _renderBuffer.Clear();
        int sequence = 0;

        for (int i = 0; i < _gameObjects.Count; i++)
        {
            var gameObject = _gameObjects[i];
            if (gameObject.IsDestroyed || !gameObject.IsActive) continue;

            var components = gameObject.Components;
            for (int j = 0; j < components.Count; j++)
            {
                var component = components[j];
                if (component.IsEnabled)
                    _renderBuffer.Add((component, sequence++));
            }
        }

        _renderBuffer.Sort((a, b) =>
        {
            int layerCmd = ((int)a.Component.RenderLayer).CompareTo((int)b.Component.RenderLayer);
            if (layerCmd != 0) return layerCmd;

            int orderCmd = a.Component.OrderInLayer.CompareTo(b.Component.OrderInLayer);
            if (orderCmd != 0) return orderCmd;

            return a.Sequence.CompareTo(b.Sequence);
        });

        for (int i = 0; i < _renderBuffer.Count; i++)
            _renderBuffer[i].Component.Render(renderer);
        
        if (ShowHitboxes)
            PhysicsDebugDraw.Draw(PhysicsWorld, renderer);
    }

    internal void EnqueueCollision(RigidBody2D receiver, Collision2D data, bool isTrigger, bool isEnter)
    {
        _collisionQueue.Add(new QueuedCollision(receiver, data, isTrigger, isEnter));
    }

    private void DispatchCollision()
    {
        if (_collisionQueue.Count == 0) return;

        for (int i = 0; i < _collisionQueue.Count; i++)
        {
            var evt = _collisionQueue[i];
            if(evt.Receiver.Owner.IsDestroyed || evt.Data.Other.IsDestroyed)
                continue;
            
            if (evt.IsTrigger)
            {
                if (evt.IsEnter) evt.Receiver.Owner.NotifyTriggerEnter(evt.Data);
                else evt.Receiver.Owner.NotifyTriggerExit(evt.Data);
            }
            else
            {
                if (evt.IsEnter) evt.Receiver.Owner.NotifyCollisionEnter(evt.Data);
                else evt.Receiver.Owner.NotifyCollisionExit(evt.Data);
            }
        }

        _collisionQueue.Clear();
    }

    public void StepPhysics(float deltaTime)
    {
        _physicsAccumulator += MathF.Min(deltaTime, 0.25f);

        while (_physicsAccumulator >= FixedDeltaTime)
        {
            for (int i = 0; i < _gameObjects.Count; i++)
            {
                var rb = _gameObjects[i].GetComponent<RigidBody2D>();
                if (rb != null && rb.BodyType == BodyType.Kinematic)
                {
                    rb.SyncFromTransform();
                }
            }

            PhysicsWorld.Step(FixedDeltaTime);

            for (int i = 0; i < _gameObjects.Count; i++)
            {
                var rb = _gameObjects[i].GetComponent<RigidBody2D>();
                if (rb != null && rb.BodyType == BodyType.Dynamic)
                    rb.SyncToTransform();
            }

            DispatchCollision();

            _physicsAccumulator -= FixedDeltaTime;
        }
    }
}