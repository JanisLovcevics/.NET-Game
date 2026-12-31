using Engine.Core;

namespace Engine.Rendering;

class SpriteAnimator : Component
{
    private readonly Dictionary<string, AnimationClip> _clips = new(StringComparer.OrdinalIgnoreCase);

    private SpriteRenderer? _sprite;
    private AnimationClip? _currentClip;
    private string? _currentName;
    private int _frameIndex;
    private float _timer;

    public string? CurrentAnimation => _currentName;
    public int CurrentFrame => _frameIndex;
    public bool IsFinished {get; private set;}

    public override void Start()
    {
        _sprite = Owner.GetComponent<SpriteRenderer>();
        ApplyCurrentFrame();
    }

    public SpriteAnimator Add(string name, AnimationClip clip)
    {
        _clips[name] = clip;
        return this;
    }

    public void Play(string name, bool restart = false)
    {
        if(!_clips.TryGetValue(name, out var clip))
            throw new KeyNotFoundException($"Animation {name} was not added to SpriteAnimator");
        
        if (!restart && _currentName == name)
            return;
        
        _currentName = name;
        _currentClip = clip;
        _frameIndex = 0;
        _timer = 0f;
        IsFinished = false;

        _sprite ??= Owner.GetComponent<SpriteRenderer>();
        ApplyCurrentFrame();
    }

    public override void Update(float deltaTime)
    {
        if (_currentClip == null || IsFinished || _currentClip.Fps <= 0f)
            return;

        if (_currentClip.Frames.Length <= 1 && _currentClip.Loop)
            return;
        
        float frameDuration = 1f / _currentClip.Fps;
        _timer += deltaTime;

        if (_timer < frameDuration)
            return;
        
        while (_timer >= frameDuration)
        {
            _timer -= frameDuration;
            _frameIndex++;

            if (_frameIndex >= _currentClip.Frames.Length)
            {
                if (_currentClip.Loop)
                {
                    _frameIndex = 0;
                }
                else
                {
                    _frameIndex = _currentClip.Frames.Length - 1;
                    IsFinished = true;
                    _timer = 0f;
                    break;
                }
            }
        }

        ApplyCurrentFrame();
    }

    public void ApplyCurrentFrame()
    {
        if (_sprite == null || _currentClip == null || _currentClip.Frames.Length == 0) 
            return;
        
        _sprite.Texture = _currentClip.Texture;
        _sprite.SourceRect = _currentClip.Frames[_frameIndex];
        _sprite.FrameOffset = _currentClip.GetOffset(_frameIndex);
    }
}