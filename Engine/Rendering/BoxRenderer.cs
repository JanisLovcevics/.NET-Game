using Engine.Core;
using Raylib_cs;

namespace Engine.Rendering;

class BoxRenderer : Component
{
    public float Width {get; set;} = 1f;
    public float Height {get; set;} = 1f;
    public Color Color {get; set;} = Color.Maroon;

    public override void Render(IRenderer renderer)
    {
        var transform = Owner.Transform;
        if (transform == null) return;

        renderer.DrawBox(
            transform.Position,
            Width * transform.Scale.X,
            Height * transform.Scale.Y,
            transform.Rotation,
            Color
        );
    }
}