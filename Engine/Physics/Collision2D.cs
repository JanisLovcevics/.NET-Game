using Engine.Core;
using System.Numerics;

namespace Engine.Physics;

readonly struct Collision2D
{
    public GameObject Other {get;}
    public RigidBody2D OtherBody {get;}
    public Vector2 Normal {get;}
    public Vector2 ContactPoint {get;}

    public Collision2D (GameObject other, RigidBody2D otherBody, Vector2 normal, Vector2 contactPoint)
    {
        Other = other;
        OtherBody = otherBody;
        Normal = normal;
        ContactPoint = contactPoint;
    }
}