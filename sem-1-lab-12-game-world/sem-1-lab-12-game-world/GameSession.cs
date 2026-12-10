using System.IO;
using System.Linq;
using GameReplay;
public class GameSession : IReplaySession
{
    private readonly World _world;
    private readonly (int X, int Y)[] _interactions;
    private readonly GameLog _log = new GameLog();
    private int _completedSteps;
    private ReplayCell? _lastTarget;
    public GameSession(string worldPath, string interactionsPath)
    {
        _world = World.Load(worldPath);
        _interactions = File.ReadAllLines(interactionsPath)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line =>
            {
                string[] parts = line.Split('|');
                return (int.Parse(parts[0]), int.Parse(parts[1]));
            })
            .ToArray();
    }
    public void Step()
    {
        if (_completedSteps >= _interactions.Length)
            return;
        var target = _interactions[_completedSteps];
        _lastTarget = new ReplayCell(target.X, target.Y);
        GameObject? obj = _world.FindAt(target.X, target.Y);
        string message = obj == null
            ? "Объект для взаимодействия отсутствует."
            : obj.Interact(_world.Player);
        _completedSteps++;
        _log.AddEvent(_completedSteps, target.X, target.Y, message);
        if (_completedSteps == _interactions.Length)
        {
            _log.AddFinalHealth(_world.Player.Health);
            _log.Save("game.log");
        }
    }
    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            _world.GetMapRows(),
            _world.Player.Health,
            _completedSteps,
            _interactions.Length,
            _lastTarget,
            _log.GetText());
    }
}
