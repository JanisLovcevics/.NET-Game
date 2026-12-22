using Engine.Physics;
using System.Numerics;
using nkast.Aether.Physics2D.Dynamics;

namespace Engine.Core;

class Transform : Component
{
    private readonly List<Transform> _children = new();

    public Transform? Parent {get; private set;}
    public IReadOnlyList<Transform> Children => _children;

    public Vector2 LocalPosition {get; set;}
    public float LocalRotation {get; set;}
    public Vector2 LocalScale {get; set;} = Vector2.One;

    public Vector2 Position
    {
        get
        {
            if (Parent == null) return LocalPosition;

            Vector2 scaled = LocalPosition * Parent.Scale;
            return Parent.Position + RotateVector(scaled, Parent.Rotation);
        }
        set
        {
            if (Parent == null)
            {
                LocalPosition = value;
                return;
            }

            Vector2 diff = value - Parent.Position;
            Vector2 unrotated = RotateVector(diff, -Parent.Rotation);
            Vector2 pScale = Parent.Scale;
            LocalPosition = new Vector2(
                pScale.X != 0f ? unrotated.X / pScale.X : 0f,
                pScale.Y != 0f ? unrotated.Y / pScale.Y : 0f
            );
        }
    }

    public float Rotation
    {
        get => Parent == null ? LocalRotation : Parent.Rotation + LocalRotation;
        set => LocalRotation = Parent == null ? value : value - Parent.Rotation;
    }

    public Vector2 Scale
    {
        get => Parent == null ? LocalScale : Parent.Scale * LocalScale;
        set
        {
            if (Parent == null)
            {
                LocalScale = value;
                return;
            }

            Vector2 pScale = Parent.Scale;
            LocalScale = new Vector2(
                pScale.X != 0f ? value.X / pScale.X : 0f,
                pScale.Y != 0f ? value.Y / pScale.Y : 0f
            );
        }
    }

    public void SetParent(Transform? newParent, bool worldPositionStays = false)
    {
        if (Parent == newParent || newParent == this || Owner.GetComponent<RigidBody2D>()?.BodyType == BodyType.Dynamic) return;

        for (var p = newParent; p != null; p = p.Parent)
        {
            if (p == this) return;
        }

        Vector2 worldPos = Position;
        float worldRot = Rotation;
        Vector2 worldScale = Scale;

        Parent?._children.Remove(this);
        Parent = newParent;
        Parent?._children.Add(this);

        if (worldPositionStays)
        {
            Position = worldPos;
            Rotation = worldRot;
            Scale = worldScale;
        }
    }

    private Vector2 RotateVector(Vector2 v, float radians)
    {
        float cos = MathF.Cos(radians);
        float sin = MathF.Sin(radians);
        return new Vector2(
            v.X * cos - v.Y * sin,
            v.X * sin + v.Y * cos
        );
    }
}