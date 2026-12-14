using System.Numerics;
using System.Runtime.InteropServices;
using nkast.Aether.Physics2D.Dynamics;
using PhysicsVector2 = nkast.Aether.Physics2D.Common.Vector2;

class RigidBody2D : Component
{
    public Body? Body {get; private set;}
    private float PolygonSkin = 0.01f;

    public BodyType BodyType
    {
        get => Body?.BodyType ?? BodyType.Dynamic;
        set {if (Body != null) Body.BodyType = value;}
    }

    public bool FixedRotation
    {
        get => Body?.FixedRotation ?? false;
        set {if (Body != null) Body.FixedRotation = value;}
    }

    public float Density {get; set;} = 1f;
    public float Friction {get; set;} = 0.4f;
    public float Restitution {get; set;} = 0f;

    public override void OnAttach()
    {
        var world = Owner.Scene?.PhysicsWorld
            ?? throw new InvalidOperationException("GameObject must be created with Scene.CreateGameObject().");
        
        var transform = Owner.GetComponent<Transform>();
        var position = transform != null
            ? new PhysicsVector2(transform.Position.X, transform.Position.Y)
            : PhysicsVector2.Zero;
        float rotation = transform?.Rotation ?? 0f;

        Body = world.CreateBody(position, rotation, BodyType.Dynamic);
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

    public void SetCirlce(float radiusMeters)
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
            Owner.Scene?.PhysicsWorld.Remove(Body);
            Body = null;
        }
    }

    public void ApplyMaterial()
    {
        if (Body == null) return;
        foreach (var fixture in Body.FixtureList)
        {
            fixture.Friction = Friction;
            fixture.Restitution = Restitution;
        }
    }
}