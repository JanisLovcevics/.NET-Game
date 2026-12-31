using System.Numerics;
using Engine.Core;
using Engine.Input;
using Engine.Physics;
using Engine.Rendering;

namespace Game.Components;

enum AttackDirection
{
    Left,
    Right
}

class MeleeAttack : Component
{
    public int Damage {get; set;} = 10;
    public float CoolDown {get; set;} = 0.5f;

    public string AttackAnimation {get; set;} = "attack";
    public int HitStartFrame {get; set;} = 2;
    public int HitEndFrame {get; set;} = 4;

    public Vector2 HorizontalSize {get; set;} = new(0.5f, 0.9f);
    public float HorizontalOffset {get; set;} = 0.5f;

    public CollisionLayer HitLayers {get; set;} = CollisionLayer.Enemy | CollisionLayer.Hazard;

    private RigidBody2D? _rb;
    private SpriteRenderer? _sprite;
    private SpriteAnimator? _animator;

    private SensorHandle? _activeSensor;
    private AttackDirection _activeDirection;
    private bool _isAttacking;
    private bool _hitBoxDone;
    private float _cooldownTimer;

    private readonly List<RigidBody2D> _frameHits = new();
    private readonly HashSet<RigidBody2D> _alreadyHit = new();

    public bool IsAttacking => _isAttacking;
    public bool IsHitBoxActive => _activeSensor != null;

    public override void Start()
    {
        _rb = Owner.GetComponent<RigidBody2D>();
        _sprite = Owner.GetComponent<SpriteRenderer>();
        _animator = Owner.GetComponent<SpriteAnimator>();
    }

    public override void Update(float deltaTime)
    {
        if (_rb == null || Owner.Scene == null) return;

        if (_isAttacking)
        {
            if (_activeSensor != null)
                ProcessHits();
            
            SyncHitboxToFrame();
        }

        if (_cooldownTimer > 0f)
            _cooldownTimer -= deltaTime;
        
        var input = Owner.Scene.Input;
        if (_cooldownTimer <= 0f && input.IsPressed(InputAction.Attack))
        {
            StartAttack(ResolveDirection(input));
        }
    }

    private AttackDirection ResolveDirection(IInput input)
    {
        bool facingLeft = _sprite?.FlipX ?? false;
        return facingLeft ? AttackDirection.Left : AttackDirection.Right;
    }

    private void StartAttack(AttackDirection direction)
    {
        if (_rb == null) return;

        EndAttack();

        _activeDirection = direction;
        _isAttacking = true;
        _hitBoxDone = false;
        _cooldownTimer = CoolDown;
        _alreadyHit.Clear();

        _animator?.Play("attack", restart: true);

        SyncHitboxToFrame();
    }

    private void SyncHitboxToFrame()
    {
        if (_animator == null)
        {
            EndAttack();
            return;
        }

        bool isSameClip = string.Equals(
            _animator.CurrentAnimation,
            AttackAnimation,
            StringComparison.OrdinalIgnoreCase);
        
        if (!isSameClip || _animator.IsFinished)
        {
            EndAttack();
            return;
        }

        int frame = _animator.CurrentFrame;
        bool inHitWindow = frame >= HitStartFrame && frame <= HitEndFrame;

        if (inHitWindow && _activeSensor == null && !_hitBoxDone)
        {
            SpawnSensor();
        }
        else if (!inHitWindow && _activeSensor != null)
        {
            RemoveSensor();
            _hitBoxDone = true;
        }
    }

    private void SpawnSensor()
    {
        if (_rb == null) return;

        Vector2 offset = _activeDirection == AttackDirection.Right
            ? new Vector2(HorizontalOffset, 0f)
            : new Vector2(-HorizontalOffset, 0f);
        
        _activeSensor =  _rb.AddSensorBox(offset, HorizontalSize, CollisionLayer.PlayerAttack, HitLayers);
    }

    private void ProcessHits()
    {
        if (_activeSensor == null || _rb == null) return;

        _activeSensor.DrainHits(_frameHits);

        for (int i = 0; i < _frameHits.Count; i++)
        {
            var targetRb = _frameHits[i];
            if (!_alreadyHit.Add(targetRb)) continue;

            var health = targetRb.Owner.GetComponent<Health>();
            if (health != null)
            {
                health.TakeDamage(Damage);
                Console.WriteLine($"Target's health: {health.CurrentHp}");
            }
        }
    }

    private void RemoveSensor()
    {
        if (_activeSensor == null || _rb == null) return;

        _rb.RemoveSensor(_activeSensor);
        _activeSensor = null;
    }

    private void EndAttack()
    {
        RemoveSensor();
        _isAttacking = false;
    }
}