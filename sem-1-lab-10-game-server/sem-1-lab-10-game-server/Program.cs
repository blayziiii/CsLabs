namespace sem_1_lab_10_game_server;

internal class Program
{
    static void Main(string[] args)
    {
        GameServer server = GameServer.Load("players.csv");

        while (true)
        {
            Console.WriteLine("\n=== ИГРОВОЙ СЕРВЕР ===");
            Console.WriteLine("1 - Подключить игрока");
            Console.WriteLine("2 - Отключить игрока");
            Console.WriteLine("3 - Показать всех игроков");
            Console.WriteLine("4 - Найти игрока");
            Console.WriteLine("5 - Изменить характеристики");
            Console.WriteLine("6 - Показать информацию");
            Console.WriteLine("7 - Сравнить скорость поиска");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите действие: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Логин: ");
                    string login = Console.ReadLine() ?? "";

                    Console.Write("Уровень: ");
                    int level = int.Parse(Console.ReadLine()!);

                    Console.Write("Здоровье: ");
                    int health = int.Parse(Console.ReadLine()!);

                    Player newPlayer = new Player(login, level, health, true);

                    if (server.ConnectPlayer(newPlayer))
                        Console.WriteLine("Игрок подключен.");
                    else
                        Console.WriteLine("Игрок с таким логином уже существует.");

                    break;

                case "2":
                    Console.Write("Логин игрока: ");
                    login = Console.ReadLine() ?? "";

                    if (server.DisconnectPlayer(login))
                        Console.WriteLine("Игрок отключен.");
                    else
                        Console.WriteLine("Игрок не найден.");

                    break;

                case "3":
                    server.ShowAllPlayers();
                    break;

                case "4":
                    Console.Write("Логин игрока: ");
                    login = Console.ReadLine() ?? "";

                    Player? found = server.FindByLogin(login);

                    if (found != null)
                        found.ShowInfo();
                    else
                        Console.WriteLine("Игрок не найден.");

                    break;

                case "5":
                    Console.Write("Логин игрока: ");
                    login = Console.ReadLine() ?? "";

                    Console.Write("Новый уровень: ");
                    level = int.Parse(Console.ReadLine()!);

                    Console.Write("Новое здоровье: ");
                    health = int.Parse(Console.ReadLine()!);

                    if (server.ChangePlayer(login, level, health))
                        Console.WriteLine("Характеристики изменены.");
                    else
                        Console.WriteLine("Игрок не найден.");

                    break;

                case "6":
                    Console.Write("Логин игрока: ");
                    login = Console.ReadLine() ?? "";

                    found = server.FindByLogin(login);

                    if (found != null)
                        found.ShowInfo();
                    else
                        Console.WriteLine("Игрок не найден.");

                    break;

                case "7":
                    Console.Write("Логин игрока для поиска: ");
                    login = Console.ReadLine() ?? "";

                    if (server.FindByLogin(login) != null)
                        server.BenchmarkSearch(login);
                    else
                        Console.WriteLine("Игрок не найден.");

                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }
}