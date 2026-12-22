using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Engine.Rendering;

class RaylibRenderer : IRenderer
{
    private const float PixelsPerMeter = 64f;
    private const float RadToDeg  = 180f / MathF.PI;

    public void BeginFrame()
    {
        BeginDrawing();
        ClearBackground(Color.RayWhite);
    }

    public void EndFrame()
    {
        EndDrawing();
    }

    public void DrawBox(Vector2 centerMeters, float widthMeters, float heightMeters, float rotationRad, Color color)
    {
        float w = widthMeters * PixelsPerMeter;
        float h = heightMeters * PixelsPerMeter;
        var rect = new Rectangle(centerMeters.X * PixelsPerMeter, centerMeters.Y * PixelsPerMeter, w, h);

        DrawRectanglePro(rect, new Vector2(w * 0.5f, h * 0.5f), rotationRad * RadToDeg, color);
    }

    public void DrawCircle(Vector2 centerMeters, float radiusMeters, Color color)
    {
        DrawCircleV(centerMeters * PixelsPerMeter, radiusMeters * PixelsPerMeter, color);
    }

    public void DrawCapsule(Vector2 centerMeters, float radiusMeters, float totalHeightMeters, float rotationRad, Color color)
    {
        Vector2 centerPx = centerMeters * PixelsPerMeter;
        float radiusPx = radiusMeters * PixelsPerMeter;
        float heightPx = totalHeightMeters * PixelsPerMeter;
        float halfShaft = MathF.Max(0f, (heightPx * 0.5f) - radiusPx);

        var axis = new Vector2(-MathF.Sin(rotationRad), MathF.Cos(rotationRad)) * halfShaft;

        DrawCircleV(centerPx - axis, radiusPx, color);
        DrawCircleV(centerPx + axis, radiusPx, color);

        if(halfShaft > 0f)
        {
            var rect = new Rectangle(centerPx.X, centerPx.Y, radiusPx * 2f, halfShaft * 2f);
            DrawRectanglePro(rect, new Vector2(radiusPx, halfShaft), rotationRad * RadToDeg, color);
        }
    }
}