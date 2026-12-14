using System.ComponentModel;
using System.Numerics;
using nkast.Aether.Physics2D.Dynamics;
using PhysicsVector2 = nkast.Aether.Physics2D.Common.Vector2;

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

    private readonly List<QueuedCollision> _collisionQueue = new();

    private float _physicsAccumulator;

    public World PhysicsWorld {get;}

    public Scene(float gravityY = 9.81f)
    {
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

    public void Render(IRenderer renderer)
    {
        for (int i = 0; i < _gameObjects.Count; i++)
            _gameObjects[i].Render(renderer);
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
                if (rb != null && rb.BodyType != BodyType.Static)
                    rb.SyncToTransform();
            }

            DispatchCollision();

            _physicsAccumulator -= FixedDeltaTime;
        }
    }
}