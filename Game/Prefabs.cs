using Engine.Core;
using Engine.Physics;
using Engine.Rendering;
using System.Numerics;
using nkast.Aether.Physics2D.Dynamics;
using Raylib_cs;
using Game.Components;

namespace Game;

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
        Vector2 size,
        Color color,
        BodyType bodyType = BodyType.Dynamic,
        bool fixedRotation = true
    )
    {
        var player = scene.CreateGameObject(name, position);
        
        player.AddComponent<RigidBody2D>(rb =>
        {
            rb.BodyType = bodyType;
            rb.Friction = 0f;
            rb.SetBox(size.X, size.Y);
            rb.FixedRotation = fixedRotation;
            rb.Mass = 1f;
        });

        player.AddComponent(new BoxRenderer
        {
            Width = size.X,
            Height = size.Y,
            Color = color
        });

        player.AddComponent(new PlayerController
        {
            HalfWidth = size.X * 0.5f,
            HalfHeight = size.Y * 0.5f,
            EdgeInset = 0.04f
        });

        return player;
    }
}