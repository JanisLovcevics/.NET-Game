using System.Numerics;
using Raylib_cs;

namespace Engine.Rendering;

interface IRenderer
{
    void BeginFrame();
    void EndFrame();
    void DrawBox(Vector2 centerMeters, float widthMeters, float heightMeters, float rotationRad, Color color);
    void DrawCircle(Vector2 centerMeters, float radiusMeters, Color color);
    void DrawCircleLines(Vector2 centerMeters, float radiusMeters, Color color);
    void DrawCapsule(Vector2 centerMeters, float radiusMeters, float totalHeightMeters, float rotationRad, Color color);
    void DrawLine(Vector2 startMeters, Vector2 endMeters, Color color);
    void DrawSprite(Texture2D texture, Rectangle sourcePx, Vector2 centerMeters, Vector2 sizeMeters, float rotationRad, Color tint, bool flipX = false, bool flipY = false);
}