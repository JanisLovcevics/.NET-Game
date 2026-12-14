using System.Runtime.Serialization.Formatters;
using nkast.Aether.Physics2D.Dynamics;
using PhysicsVector2 = nkast.Aether.Physics2D.Common.Vector2;

class Scene
{
    private const float FixedDeltaTime = 1f / 60f;

    private readonly List<GameObject> _gameObjects = new();
    private readonly List<GameObject> _pendingAdd = new();
    private float _physicsAccumulator;

    public World PhysicsWorld {get;}

    public Scene(float gravityY = 9.81f)
    {
        PhysicsWorld = new World(new PhysicsVector2(0f, gravityY));
    }

    public GameObject CreateGameObject(string name = "Entity")
    {
        var gameObject = new GameObject(name) {Scene = this};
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

        for (int i = 0; i < _gameObjects.Count; i++)
            _gameObjects[i].Update(deltaTime);
        
        StepPhysics(deltaTime);

        _gameObjects.RemoveAll(gameObject => gameObject.IsDestroyed);
    }

    public void Render(IRenderer renderer)
    {
        for (int i = 0; i < _gameObjects.Count; i++)
            _gameObjects[i].Render(renderer);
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

            _physicsAccumulator -= FixedDeltaTime;
        }
    }
}