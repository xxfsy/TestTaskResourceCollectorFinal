public interface ITickable
{
    public void Tick();

    public void SetTickCooldown(float cooldown);

    public float TickCooldown { get; } // время в секундах между тиками
}
