using Engine.Core;

namespace Game.Components;

class Health : Component
{
    public int MaxHp {get;}
    public int CurrentHp {get; private set;}
    public bool DestroyOnDeath {get; set;} = true;

    public event Action<int>? OnDamaged;
    public event Action? OnDied;

    public Health(int maxHp)
    {
        MaxHp = Math.Max(1, maxHp);
        CurrentHp = MaxHp;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || CurrentHp <= 0) return;

        CurrentHp = Math.Max(0, CurrentHp - amount);
        OnDamaged?.Invoke(amount);

        if (CurrentHp == 0)
        {
            OnDied?.Invoke();
            if (DestroyOnDeath)
                Owner.Destroy();
        }
    }

    public void Heal (int amount)
    {
        if (amount <= 0 || CurrentHp <= 0) return;
        CurrentHp = Math.Min(MaxHp, CurrentHp + amount);
    }
}