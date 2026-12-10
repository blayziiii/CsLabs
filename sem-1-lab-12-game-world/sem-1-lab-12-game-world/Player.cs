public class Player
{
    public int Health { get; private set; } = 30;
    public void TakeDamage(int damage)
    {
        if (damage < 0)
            throw new ArgumentOutOfRangeException(nameof(damage));

        Health = Math.Max(0, Health - damage);
    }
    public void Heal(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Health = Math.Min(30, Health + amount);
    }
}
