using System.Numerics;
using nkast.Aether.Physics2D.Dynamics;
using Raylib_cs;

static class Prefabs
{
    public static GameObject CreateBox (
        Scene scene,
        string name,
        Vector2 position,
        Vector2 size,
        Color color,
        BodyType bodyType = BodyType.Static,
        float rotation = 0f)
    {
        var gameObject = scene.CreateGameObject(name, position);
        gameObject.Transform.Rotation = rotation;

        gameObject.AddComponent<RigidBody2D>(rb =>
        {
            rb.BodyType = bodyType;
            rb.SetBox(size.X, size.Y);
        });

        gameObject.AddComponent(new BoxRenderer
        {
            Width = size.X,
            Height = size.Y,
            Color = color
        });

        return gameObject;
    }

    public static GameObject CreatePlayer(
        Scene scene,
        string name,
        Vector2 position,
        float radiusMeters,
        float totalHeightMeters,
        Color color,
        BodyType bodyType = BodyType.Dynamic,
        bool fixedRotation = true
    )
    {
        var player = scene.CreateGameObject(name, position);
        
        player.AddComponent<RigidBody2D>(rb =>
        {
            rb.BodyType = bodyType;
            rb.SetCapsule(radiusMeters, totalHeightMeters);
            rb.FixedRotation = fixedRotation;
        });

        player.AddComponent(new CapsuleRenderer
        {
            Radius = radiusMeters,
            TotalHeight = totalHeightMeters,
            Color = color
        });

        return player;
    }
}