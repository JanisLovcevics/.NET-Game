using System.Numerics;
using System.Runtime.Versioning;
using Raylib_cs;

namespace Engine.Rendering;

class AnimationClip
{
    public Texture2D Texture {get;}
    public Rectangle[] Frames {get;}
    public float Fps {get;}
    public bool Loop {get;}

    public Vector2 ClipOffset {get; private set;} = Vector2.Zero;
    private Vector2[]? _frameOffsets;

    public AnimationClip(Texture2D texture, Rectangle[] frames, float fps = 10f, bool loop = true)
    {
        Texture = texture;
        Frames = frames;
        Fps = fps;
        Loop = loop;
    }

    public static AnimationClip FromStrip(
        Texture2D texture,
        int frameCount,
        float fps = 10f,
        bool loop = true)
    {
        int frameWidth = texture.Width / frameCount;
        int frameHeight = texture.Height;
        return FromGrid(texture, frameWidth, frameHeight, frameCount, fps, loop, row: 0, startColumn: 0);
    }

    public static AnimationClip FromGrid(
        Texture2D texture,
        int frameWidth,
        int frameHeight,
        int frameCount,
        float fps = 10f,
        bool loop = true,
        int row = 0,
        int startColumn = 0)
    {
        var frames = new Rectangle[frameCount];
        for (int i = 0; i < frameCount; i++)
        {
            frames[i] = new Rectangle(
                (startColumn + i) * frameWidth,
                row * frameWidth,
                frameWidth,
                frameHeight
            );
        }

        return new AnimationClip(texture, frames, fps, loop);
    }

    public static AnimationClip Single(Texture2D texture, float fps = 0f, bool loop = true)
    {
        return new AnimationClip(
            texture,
            [new Rectangle(0f, 0f, texture.Width, texture.Height)],
            fps,
            loop
        );
    }

    public AnimationClip WithOffset(Vector2 offset)
    {
        ClipOffset = offset;
        return this;
    }

    public AnimationClip WithFrameOffset(int frameIndex, Vector2 offset)
    {
        if (frameIndex < 0 || frameIndex >= Frames.Length)
            throw new ArgumentOutOfRangeException(nameof(frameIndex));
        
        _frameOffsets ??= new Vector2[Frames.Length];
        _frameOffsets[frameIndex] = offset;
        return this;
    }

    public AnimationClip WithFrameOffsets(params Vector2[] offsets)
    {
        _frameOffsets = offsets;
        return this;
    }

    public Vector2 GetOffset(int frameIndex)
    {
        Vector2 perFrame = (_frameOffsets != null && frameIndex < _frameOffsets.Length)
            ? _frameOffsets[frameIndex]
            : Vector2.Zero;
        
        return ClipOffset + perFrame;
    }
}