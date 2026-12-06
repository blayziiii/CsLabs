using System.Diagnostics;
using System.IO;

namespace sem_1_lab_10_game_server;

public class GameServer
{
    private List<Player> players = new();
    private Dictionary<string, Player> playersByLogin = new();

    public static GameServer Load(string path)
    {
        GameServer server = new GameServer();

        string[] lines = File.ReadAllLines(path);

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split('|');

            string login = parts[0];
            int level = int.Parse(parts[1]);
            int health = int.Parse(parts[2]);
            bool isOnline = bool.Parse(parts[3]);

            Player player = new Player(login, level, health, isOnline);

            server.ConnectPlayer(player);
        }

        return server;
    }

    public bool ConnectPlayer(Player player)
    {
        if (playersByLogin.ContainsKey(player.Login))
            return false;

        players.Add(player);
        playersByLogin.Add(player.Login, player);

        return true;
    }

    public bool DisconnectPlayer(string login)
    {
        Player? player = FindByLogin(login);

        if (player == null)
            return false;

        player.SetOnline(false);

        return true;
    }

    public List<Player> GetAllPlayers()
    {
        return players;
    }

    public Player? FindByLogin(string login)
    {
        playersByLogin.TryGetValue(login, out Player? player);

        return player;
    }

    public Player? FindByLoginList(string login)
    {
        foreach (Player player in players)
        {
            if (player.Login == login)
                return player;
        }

        return null;
    }

    public bool ChangePlayer(string login, int level, int health)
    {
        Player? player = FindByLogin(login);

        if (player == null)
            return false;

        player.SetLevel(level);
        player.SetHealth(health);

        return true;
    }

    public void ShowAllPlayers()
    {
        foreach (Player player in players)
        {
            player.ShowInfo();
            Console.WriteLine("--------------------");
        }
    }

    public void BenchmarkSearch(string login)
    {
        const int iterations = 10000;

        Stopwatch stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < iterations; i++)
        {
            FindByLoginList(login);
        }

        stopwatch.Stop();

        double listTime = stopwatch.Elapsed.TotalMilliseconds;

        stopwatch.Restart();

        for (int i = 0; i < iterations; i++)
        {
            FindByLogin(login);
        }

        stopwatch.Stop();

        double dictionaryTime = stopwatch.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Поиск через список: {listTime} мс");
        Console.WriteLine($"Поиск через словарь: {dictionaryTime} мс");
    }
}