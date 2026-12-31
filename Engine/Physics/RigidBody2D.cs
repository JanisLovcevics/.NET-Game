using Engine.Core;
using System.Numerics;
using nkast.Aether.Physics2D.Dynamics;
using nkast.Aether.Physics2D.Dynamics.Contacts;
using PhysicsVector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace Engine.Physics;

class RigidBody2D : Component
{
    private readonly Dictionary<RigidBody2D, int> _solidContacts = new();
    private readonly Dictionary<RigidBody2D, int> _triggerContacts = new();
    
    public Body? Body {get; private set;}
    public bool IsSensor {get; set;} = false;

    private const float PolygonSkin = 0.01f;

    public CollisionLayer Layer {get; set;} = CollisionLayer.Ground;
    public CollisionLayer CollidesWith {get; set;} = CollisionLayer.All;

    public BodyType BodyType
    {
        get => Body?.BodyType ?? BodyType.Dynamic;
        set
        {
            if (Body == null) return;

            if (value == BodyType.Dynamic && Owner.GetComponent<Transform>()?.Parent != null)
                throw new InvalidOperationException($"Child object {Owner.Name} cannot have Dynamic RigidBody2D. Use Kinematic.");
            
            Body.BodyType = value;
        }
    }

    public bool IsDynamic => Body?.BodyType == BodyType.Dynamic;

    public bool FixedRotation
    {
        get => Body?.FixedRotation ?? false;
        set {if (Body != null) Body.FixedRotation = value;}
    }

    public float Density {get; set;} = 1f;
    public float Friction {get; set;} = 0.4f;
    public float Restitution {get; set;} = 0f;

    public Vector2 Velocity
    {
        get => Body != null ? new Vector2(Body.LinearVelocity.X, Body.LinearVelocity.Y) : Vector2.Zero;
        set { if (Body != null) Body.LinearVelocity = new PhysicsVector2(value.X, value.Y);}
    }

    public void ApplyLinearImpulse(Vector2 impulse)
    {
        Body?.ApplyLinearImpulse(new PhysicsVector2(impulse.X, impulse.Y));
    }

    public override void OnAttach()
    {
        var world = Owner.Scene?.PhysicsWorld
            ?? throw new InvalidOperationException("GameObject must be created with Scene.CreateGameObject().");
        
        var transform = Owner.GetComponent<Transform>();
        var position = transform != null
            ? new PhysicsVector2(transform.Position.X, transform.Position.Y)
            : PhysicsVector2.Zero;
        float rotation = transform?.Rotation ?? 0f;

        var initialType = transform?.Parent != null ? BodyType.Kinematic : BodyType.Dynamic;
        Body = world.CreateBody(position, rotation, initialType);

        Body.Tag = this;
        Body.OnCollision += HandleCollision;
        Body.OnSeparation += HandleSeparation;
    }

    public void SetBox(float widthMeters, float heightMeters)
    {
        if (Body == null) return;
        SyncFromTransform();

        float physW = MathF.Max(PolygonSkin, widthMeters - PolygonSkin * 2f);
        float physH = MathF.Max(PolygonSkin, heightMeters - PolygonSkin * 2f);

        Body.CreateRectangle(physW, physH, Density, PhysicsVector2.Zero);
        ApplyMaterial();
    }

    public void SetCircle(float radiusMeters)
    {
        if (Body == null) return;
        SyncFromTransform();
        Body.CreateCircle(radiusMeters, Density, PhysicsVector2.Zero);
        ApplyMaterial();
    }

    public void SetCapsule(float radiusMeters, float totalHeightMeters)
    {
        if (Body == null) return;
        SyncFromTransform();
        
        float shaftHeight = totalHeightMeters - 2f * radiusMeters;
        if(shaftHeight <= 0.001f) 
            Body.CreateCircle(radiusMeters, Density, PhysicsVector2.Zero);
        else
        {
            float halfShaft = shaftHeight * 0.5f;
            Body.CreateRectangle(MathF.Max(PolygonSkin, radiusMeters * 2f - PolygonSkin * 2f), shaftHeight, Density, PhysicsVector2.Zero);
            Body.CreateCircle(radiusMeters, Density, new PhysicsVector2(0f, halfShaft));
            Body.CreateCircle(radiusMeters, Density, new PhysicsVector2(-0f, -halfShaft));
        }
            
        ApplyMaterial();
    }

    public void SyncFromTransform()
    {
        if (Body == null) return;
        var transform = Owner.GetComponent<Transform>();
        if (transform == null) return;

        Body.Position = new PhysicsVector2(transform.Position.X, transform.Position.Y);
        Body.Rotation = transform.Rotation;
    }

    public void SyncToTransform()
    {
        if (Body == null) return;
        var transform = Owner.GetComponent<Transform>();
        if(transform == null) return;

        transform.Position = new Vector2(Body.Position.X, Body.Position.Y);
        transform.Rotation = Body.Rotation;
    }

    public override void OnDestroy()
    {
        if (Body != null)
        {
            Body.OnCollision -= HandleCollision;
            Body.OnSeparation -= HandleSeparation;
            Body.Tag = null;
            Owner.Scene?.PhysicsWorld.Remove(Body);
            Body = null;
        }

        _solidContacts.Clear();
        _triggerContacts.Clear();
    }

    public void ApplyMaterial()
    {
        if (Body == null) return;
        foreach (var fixture in Body.FixtureList)
        {
            if (fixture.Tag is SensorHandle) continue;
            fixture.Friction = Friction;
            fixture.Restitution = Restitution;
            fixture.IsSensor = IsSensor;
            fixture.CollisionCategories = (Category)Layer;
            fixture.CollidesWith = (Category)CollidesWith;
        }
    }

    private bool HandleCollision(Fixture sender, Fixture other, Contact contact)
    {
        if (other.Body.Tag is not RigidBody2D otherRb || otherRb == this)
            return true;
        
        if (sender.Tag is SensorHandle || other.Tag is SensorHandle)
            return true;
        
        bool isTrigger = sender.IsSensor || other.IsSensor;
        var map = isTrigger ? _triggerContacts : _solidContacts;

        map.TryGetValue(otherRb, out int count);
        map[otherRb] = count + 1;

        if (count == 0)
        {
            contact.GetWorldManifold(out var rawNormal, out var points);
            var n = sender == contact.FixtureA ? -rawNormal : rawNormal;

            var info = new Collision2D (
                otherRb.Owner,
                otherRb,
                new Vector2(n.X, n.Y),
                new Vector2(points[0].X, points[0].Y)
            );

            Owner.Scene?.EnqueueCollision(this, info, isTrigger, isEnter: true);
        }

        return true;
    }

    private void HandleSeparation(Fixture sender, Fixture other, Contact contact)
    {
        if (other.Body.Tag is not RigidBody2D otherRb || otherRb == this)
            return;
        
        if (sender.Tag is SensorHandle || other.Tag is SensorHandle)
            return;
        
        bool isTrigger = sender.IsSensor || other.IsSensor;
        var map = isTrigger ? _triggerContacts : _solidContacts;

        if (!map.TryGetValue(otherRb, out int count))
            return;
        
        if (count <= 1)
        {
            map.Remove(otherRb);
            var info = new Collision2D(otherRb.Owner, otherRb, Vector2.Zero, Vector2.Zero);
            Owner.Scene?.EnqueueCollision(this, info, isTrigger, isEnter: false);
        }
        else
        {
            map[otherRb] = count - 1;
        }
    }

    public SensorHandle? AddSensorBox(
        Vector2 localOffset,
        Vector2 size,
        CollisionLayer layer,
        CollisionLayer collidesWith
    )
    {
        if (Body == null) return null;

        var fixture = Body.CreateRectangle(
            size.X,
            size.Y,
            density: 0f,
            offset: new PhysicsVector2(localOffset.X, localOffset.Y)
        );

        return ConfigureSensor(fixture, layer, collidesWith);
    }

    public SensorHandle? AddSensorPolygon(
        IReadOnlyList<Vector2> localVertices,
        CollisionLayer layer,
        CollisionLayer collidesWith
    )
    {
        if (Body == null || localVertices.Count < 3) return null;

        var verts = new nkast.Aether.Physics2D.Common.Vertices(localVertices.Count);
        for (int i = 0; i < localVertices.Count; i++)
            verts.Add(new PhysicsVector2(localVertices[i].X, localVertices[i].Y));
        
        var fixture = Body.CreatePolygon(verts, density: 0f);
        return ConfigureSensor(fixture, layer, collidesWith);
    }

    public void RemoveSensor(SensorHandle? handle)
    {
        if (Body == null || handle == null) return;
        Body.Remove(handle.Fixture);
    }

    public SensorHandle ConfigureSensor(Fixture fixture, CollisionLayer layer, CollisionLayer collidesWith)
    {
        var handle = new SensorHandle(fixture);
        fixture.IsSensor = true;
        fixture.CollisionCategories = (Category)layer;
        fixture.CollidesWith = (Category)collidesWith;
        fixture.Tag = handle;

        fixture.OnCollision += (_, other, _) =>
        {
            if (other.IsSensor) return true;
            if (other.Body.Tag is not RigidBody2D otherRb) return true;
            if (otherRb == this || otherRb.Owner.IsDestroyed || !otherRb.Owner.IsActiveHierarchy) return true;

            handle.RecordHit(otherRb);
            return true;
        };

        Body!.Awake = true;
        return handle;
    }
}