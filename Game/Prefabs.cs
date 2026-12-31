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
        BodyType bodyType = BodyType.Static,
        float rotation = 0f,
        CollisionLayer layer = CollisionLayer.Ground,
        CollisionLayer collidesWith = CollisionLayer.All,
        RenderLayer renderLayer = RenderLayer.Environment,
        int orderInLayer = 0)
    {
        var gameObject = scene.CreateGameObject(name, position);
        gameObject.Transform.Rotation = rotation;

        gameObject.AddComponent<RigidBody2D>(rb =>
        {
            rb.BodyType = bodyType;
            rb.Layer = layer;
            rb.CollidesWith = collidesWith;
            rb.SetBox(size.X, size.Y);
        });

        gameObject.AddComponent(new SpriteRenderer
        {
            Texture = scene.Textures.Load("Assets/Sprites/floor.png", wrap: TextureWrap.Repeat),
            PixelsPerUnit = 8f,
            SizeMeters = size,
            RenderLayer = renderLayer,
            OrderInLayer = orderInLayer,
            Tiled = true
        });

        return gameObject;
    }

    public static GameObject CreatePlayer(
        Scene scene,
        string name,
        Vector2 position,
        Vector2 size,
        BodyType bodyType = BodyType.Dynamic,
        bool fixedRotation = true
    )
    {
        var player = scene.CreateGameObject(name, position);
        
        player.AddComponent<RigidBody2D>(rb =>
        {
            rb.BodyType = bodyType;
            rb.Friction = 0f;
            rb.Layer = CollisionLayer.Player;
            rb.CollidesWith = CollisionLayer.Ground;
            rb.SetBox(size.X, size.Y);
            rb.FixedRotation = fixedRotation;
        });

        player.AddComponent(new SpriteRenderer{
            Texture = scene.Textures.Load("Assets/Sprites/player.png"),
            PixelsPerUnit = 16f,
            RenderLayer = RenderLayer.Player,
            OrderInLayer = 0,
            Offset = new(0, -0.3f)
        });

        var animator = new SpriteAnimator()
            .Add("idle", AnimationClip.FromStrip(scene.Textures.Load("Assets/Sprites/player_idle.png"), frameCount: 2, loop: true, fps: 3f))
            .Add("walk", AnimationClip.FromStrip(scene.Textures.Load("Assets/Sprites/player_walk2.png"), frameCount: 5, loop: true, fps: 10f))
            .Add("jump", AnimationClip.Single(scene.Textures.Load("Assets/Sprites/player_jump.png")))
            .Add("fall", AnimationClip.Single(scene.Textures.Load("Assets/Sprites/player_fall.png")))
            .Add("attack", AnimationClip.FromStrip(scene.Textures.Load("Assets/Sprites/player_attack.png"), frameCount: 6, loop: false, fps: 12f));
        
        player.AddComponent(animator);

        player.AddComponent(new PlayerController
        {
            HalfWidth = size.X * 0.5f,
            HalfHeight = size.Y * 0.5f,
            EdgeInset = 0.04f,
            RenderLayer = RenderLayer.Debug
        });

        player.AddComponent(new Health(100));

        player.AddComponent<MeleeAttack>();

        return player;
    }

    public static GameObject CreateDoll(
        Scene scene,
        string name,
        Vector2 position,
        float radius,
        float totalHeight,
        Color color,
        CollisionLayer layer = CollisionLayer.Enemy
    )
    {
        var doll = scene.CreateGameObject(name, position);

        doll.AddComponent<RigidBody2D>(_rb =>
        {
            _rb.BodyType = BodyType.Dynamic;
            _rb.Layer = layer;
            _rb.CollidesWith = CollisionLayer.Ground | CollisionLayer.Player | CollisionLayer.PlayerAttack;
            _rb.SetCapsule(radius, totalHeight);
            _rb.FixedRotation = true;
        });

        doll.AddComponent(new CapsuleRenderer
        {
            Radius = radius,
            TotalHeight = totalHeight,
            Color = color
        });

        doll.AddComponent(new Health(40));

        return doll;
    }
}