using System.ComponentModel;
using Raylib_cs;

class BoxRenderer : Component
{
    public float Width {get; set;} = 1f;
    public float Height {get; set;} = 1f;
    public Color Color {get; set;} = Color.Maroon;

    public override void Render(IRenderer renderer)
    {
        var transform = Owner.GetComponent<Transform>();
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