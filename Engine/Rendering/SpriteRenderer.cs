using System.Numerics;
using Engine.Core;
using Raylib_cs;

namespace Engine.Rendering;

class SpriteRenderer : Component
{
    public const float DefaultPixelsPerUnit = 100f;

    public Texture2D Texture {get; set;}
    public Rectangle? SourceRect {get; set;}
    public float PixelsPerUnit {get; set;} = DefaultPixelsPerUnit;
    public Vector2 Offset {get; set;} = Vector2.Zero;
    public Vector2 FrameOffset {get; set;} = Vector2.Zero;
    public Color Tint {get; set;} = Color.White;
    public bool FlipX {get; set;}
    public bool FLipY {get; set;}
    public Vector2? SizeMeters {get; set;}
    public bool Tiled {get; set;}

    public override void Render(IRenderer renderer)
    {
        var transform = Owner.Transform;
        if (transform == null || Texture.Id == 0 || PixelsPerUnit <= 0f) return;

        Rectangle src;
        Vector2 sizeMeters;
        
        if (Tiled && SizeMeters.HasValue)
        {
            sizeMeters = SizeMeters.Value * transform.Scale;
            src = new Rectangle(
                0f,
                0f,
                sizeMeters.X * PixelsPerUnit,
                sizeMeters.Y * PixelsPerUnit
            );
        }
        else
        {
            src = SourceRect ?? new Rectangle(0f, 0f, Texture.Width, Texture.Height);

            sizeMeters = SizeMeters.HasValue
                ? SizeMeters.Value * transform.Scale
                : new Vector2(
                (MathF.Abs(src.Width) / PixelsPerUnit) * transform.Scale.X,
                (MathF.Abs(src.Height) / PixelsPerUnit) * transform.Scale.Y
            );
        }
        
        Vector2 totalOffset = Offset + FrameOffset;
        Vector2 offset = new Vector2(FlipX ? -totalOffset.X : totalOffset.X, FLipY ? -totalOffset.Y : totalOffset.Y);
        Vector2 worldPos = transform.Position + offset;

        renderer.DrawSprite(
            Texture,
            src,
            worldPos,
            sizeMeters,
            transform.Rotation,
            Tint,
            FlipX,
            FLipY
        );
    }
}