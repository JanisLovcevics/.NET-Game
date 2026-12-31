using System.Numerics;
using Engine.Core;
using Engine.Input;
using Engine.Physics;
using Engine.Rendering;

namespace Game.Components;

class PlayerController : Component
{
    public float MoveSpeed {get; set;} = 5f;
    public float JumpSpeed {get; set;} = 9f;

    public float HalfWidth { get; set; } = 0.4f;
    public float HalfHeight { get; set; } = 1.0f;
    public float EdgeInset { get; set; } = 0.04f;
    public float GroundCheckDistance { get; set; } = 0.08f;
    public float MinGroundNormalY { get; set; } = 0.7f;
    public bool IsGrounded {get; private set;}

    private RigidBody2D? _rb;
    private float _groundCheckLockout;
    private SpriteRenderer? _sprite;
    private SpriteAnimator? _animator;
    private MeleeAttack? _melee;


    public override void Start()
    {
        _rb = Owner.GetComponent<RigidBody2D>();
        _sprite = Owner.GetComponent<SpriteRenderer>();
        _animator = Owner.GetComponent<SpriteAnimator>();
        _melee = Owner.GetComponent<MeleeAttack>();
    }

    public override void Update(float deltaTime)
    {
        if (_rb == null || _sprite == null || Owner.Scene == null) return;

        if (_groundCheckLockout > 0f)
            _groundCheckLockout -= deltaTime;
        
        IsGrounded = _groundCheckLockout <= 0f && CheckGrounded();

        var input = Owner.Scene.Input;

        float dir = 0f;
        if (input.IsDown(InputAction.MoveLeft)) dir -= 1f;
        if (input.IsDown(InputAction.MoveRight)) dir += 1f;

        var velocity = _rb.Velocity;
        velocity.X = dir * MoveSpeed;

        if (input.IsPressed(InputAction.Jump) && IsGrounded)
        {
            velocity.Y = -JumpSpeed;
            _groundCheckLockout = 0.08f;
            IsGrounded = false;
        }

        _rb.Velocity = velocity;

        UpdateAnimation(dir, velocity);
    }

    private bool CheckGrounded()
    {
        if (_rb == null || Owner.Scene == null) return false;

        Vector2 center = Owner.Transform.Position;

        float rayOffsetX = MathF.Max(0f, HalfWidth - EdgeInset);

        float startY = center.Y + MathF.Max(0f, HalfHeight - 0.1f);
        float endY = center.Y + HalfHeight + GroundCheckDistance;

        var leftStart = new Vector2(center.X - rayOffsetX, startY);
        var leftEnd = new Vector2(center.X - rayOffsetX, endY);

        var rightStart = new Vector2(center.X + rayOffsetX, startY);
        var rightEnd = new Vector2(center.X + rayOffsetX, endY);

        return CastGroundRay(leftStart, leftEnd) || CastGroundRay(rightStart, rightEnd);
    }

    private bool CastGroundRay(Vector2 start, Vector2 end)
    {
        return Owner.Scene!.Raycast(
                start, 
                end, 
                out var hit, 
                ignoreBody: _rb,
                layerMask: CollisionLayer.Ground)
            && hit.Normal.Y <= -MinGroundNormalY;
    }

    private void UpdateAnimation(float dir, Vector2 velocity)
    {
        if (_sprite != null)
        {
            if (dir < 0f) _sprite.FlipX = true;
            else if (dir > 0f) _sprite.FlipX = false;
        }

        if (_animator == null) return;

        if (_melee?.IsAttacking == true)
            return;

        if (!IsGrounded)
        {
            _animator.Play(velocity.Y < 0f ? "jump" : "fall");
        }
        else if (MathF.Abs(dir) >= 0.01f)
        {
            _animator.Play("walk");
        }
        else
        {
            _animator.Play("idle");
        }
    }
}