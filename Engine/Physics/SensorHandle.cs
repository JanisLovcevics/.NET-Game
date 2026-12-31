using nkast.Aether.Physics2D.Dynamics;

namespace Engine.Physics;

sealed class SensorHandle
{
    internal Fixture Fixture {get;}
    private readonly List<RigidBody2D> _pendingHits = new();

    internal SensorHandle(Fixture fixture)
    {
        Fixture = fixture;
    }

    internal void RecordHit(RigidBody2D other)
    {
        if (!_pendingHits.Contains(other))
            _pendingHits.Add(other);
    }

    public void DrainHits(List<RigidBody2D> destination)
    {
        destination.Clear();
        if (_pendingHits.Count == 0) return;

        destination.AddRange(_pendingHits);
        _pendingHits.Clear();
    }
}