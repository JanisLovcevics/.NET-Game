namespace Engine.Physics;

[Flags]
enum CollisionLayer
{
    None         = 0,
    Ground       = 1 << 0,
    Player       = 1 << 1,
    All          = int.MaxValue
}