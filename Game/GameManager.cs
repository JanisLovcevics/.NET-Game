using Engine.Core;
using Engine.Rendering;
using Raylib_cs;
using static Raylib_cs.Raylib;
using System.Numerics;
using nkast.Aether.Physics2D.Dynamics;
using Engine.Input;

namespace Game;

class GameManager
{
    static void Main()
    {
        InitWindow(1200, 800, "Game");
        SetTargetFPS(60);

        IRenderer renderer = new RaylibRenderer();
        IInput input = new RaylibInput();
        var scene = new Scene(input, gravityY: 9.81f);

        var floor = Prefabs.CreateBox(scene, "Floor", new(6.25f, 8.5f), new(4f, 1f), Color.DarkBrown);
        var player = Prefabs.CreatePlayer(scene, "Player", new(6.25f, 5f), new(0.8f, 1.6f), Color.Beige);

        while(!WindowShouldClose())
        {
            float deltaTime = GetFrameTime();
            scene.Update(deltaTime);

            renderer.BeginFrame();
                scene.Render(renderer);
            renderer.EndFrame();
        }

        CloseWindow();
    }
}