using Engine.Core;
using Engine.Rendering;
using Raylib_cs;
using static Raylib_cs.Raylib;
using System.Numerics;
using Engine.Input;

namespace Game;

class GameManager
{
    static void Main()
    {
        InitWindow(1200, 800, "Game");
        SetTargetFPS(60);

        IRenderer renderer = new RaylibRenderer();
        using var textures = new TextureCache();
        IInput input = new RaylibInput();
        var scene = new Scene(input, textures, gravityY: 20f);

        var floor = Prefabs.CreateBox(scene, "Floor", new(9.5f, 8.5f), new(16f, 1f), Color.DarkBrown);
        var player = Prefabs.CreatePlayer(scene, "Player", new(6.25f, 5f), new(0.8f, 1.6f), Color.Beige);

        while(!WindowShouldClose())
        {
            float deltaTime = GetFrameTime();
            scene.Update(deltaTime);

            renderer.BeginFrame();
                scene.Render(renderer);
            renderer.EndFrame();
        }

        textures.Dispose();

        CloseWindow();
    }
}