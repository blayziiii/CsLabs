public class Fire : GameObject
{
    public Fire(int x, int y) : base(x, y)
    {
    }
    public override char MapSymbol => 'F';
    public override string Interact(Player player)
    {
        int before = player.Health;
        player.Heal(5);
        int restored = player.Health - before;

        return restored > 0
            ? $"Костёр восстановил {restored} здоровья. Здоровье: {player.Health}."
            : "Здоровье уже максимальное. Костёр не восстановил здоровье.";
    }
}
