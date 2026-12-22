using System.Numerics;
using Engine.Core;

namespace Engine.Physics;

readonly struct RaycastHit2D
{
    public GameObject GameObject {get;}
    public RigidBody2D RigidBody {get;}
    public Vector2 Point {get;}
    public Vector2 Normal {get;}
    public float Fraction {get;}

    public RaycastHit2D (
        GameObject gameObject,
        RigidBody2D rigidBody,
        Vector2 point,
        Vector2 normal,
        float fraction
    )
    {
        GameObject = gameObject;
        RigidBody = rigidBody;
        Point = point;
        Normal = normal;
        Fraction = fraction;
    }
}