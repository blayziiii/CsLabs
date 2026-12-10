using System.Text;
public class GameLog
{
    private readonly StringBuilder _builder = new();
    public void AddEvent(int step, int x, int y, string message)
    {
        _builder.AppendGameEvent(step, x, y, message);
    }
    public void AddFinalHealth(int health)
    {
        _builder.AppendLine($"Итоговое здоровье: {health}");
    }
    public string GetText() => _builder.ToString();
    public void Save(string path)
    {
        File.WriteAllText(path, GetText());
    }
}
