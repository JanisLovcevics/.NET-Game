namespace Engine.Physics;

[Flags]
enum CollisionLayer
{
    None         = 0,
    Ground       = 1 << 0,
    Player       = 1 << 1,
    Enemy        = 1 << 2,
    PlayerAttack = 1 << 3,
    EnemyAttack  = 1 << 4,
    Hazard       = 1 << 5,
    PickUp       = 1 << 6,
    All          = int.MaxValue
}