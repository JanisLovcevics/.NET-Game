using Raylib_cs;

class CapsuleRenderer : Component
{
    public float Radius {get; set;} = 0.4f;
    public float TotalHeight {get; set;} = 1.6f;
    public Color Color {get; set;} = Color.Maroon;

    public override void Render(IRenderer renderer)
    {
        var transform = Owner.GetComponent<Transform>();
        if (transform == null) return;

        renderer.DrawCapsule(
            transform.Position,
            Radius * transform.Scale.X,
            TotalHeight * transform.Scale.Y,
            transform.Rotation,
            Color
        );
    }
}