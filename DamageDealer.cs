class DamageDealer : Component
{
    int Damage { get; set; } = 10;
    public bool DestroyOnHit {get; set;} = false;

    public override void OnTriggerEnter(Collision2D trigger) => TryDealDamage(trigger.Other);
    public override void OnCollisionEnter(Collision2D collision) => TryDealDamage(collision.Other);

    private void TryDealDamage(GameObject target)
    {
        var health = target.GetComponent<Health>();
        if(health != null)
            health.TakeDamage(Damage);
        
        if (DestroyOnHit)
            Owner.Destroy();
    }
}