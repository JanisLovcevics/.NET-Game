using Raylib_cs;
using static Raylib_cs.Raylib;
using System.Numerics;
using nkast.Aether.Physics2D.Dynamics;

class GameManager
{
    static void Main()
    {
        InitWindow(800, 600, "Game");
        SetTargetFPS(60);

        IRenderer renderer = new RaylibRenderer();
        var scene = new Scene(gravityY: 9.81f);

        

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