public class Chest : GameObject
{
    private bool _opened;
    public Chest(int x, int y) : base(x, y)
    {
    }
    public override char MapSymbol => _opened ? 'c' : 'C';
    public override string Interact(Player player)
    {
        if (_opened)
            return "Сундук уже открыт.";
        _opened = true;
        return "Сундук открыт!";
    }
}
