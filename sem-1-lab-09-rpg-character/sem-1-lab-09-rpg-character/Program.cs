
namespace sem_1_lab_09_rpg_character;

using System.IO;

internal class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Загрузка данных персонажа
            string text = File.ReadAllText("character.txt");
            string[] parts = text.Split('|');

            int maxHealth = int.Parse(parts[2]);
            int level = int.Parse(parts[3]);
            int experience = int.Parse(parts[4]);
            int gold = int.Parse(parts[5]);
            int strength = int.Parse(parts[6]);
            int defense = int.Parse(parts[7]);

            Character character = new Character(
                parts[0],
                parts[1],
                maxHealth,
                level,
                experience,
                gold,
                strength,
                defense
            );

            string choice;

            do
            {
                Console.WriteLine("\n===== МЕНЮ ПЕРСОНАЖА =====");
                Console.WriteLine("1. Показать характеристики");
                Console.WriteLine("2. Получить урон");
                Console.WriteLine("3. Восстановить здоровье");
                Console.WriteLine("4. Получить опыт");
                Console.WriteLine("5. Получить золото");
                Console.WriteLine("6. Потратить золото");
                Console.WriteLine("0. Выход");

                Console.Write("Выберите действие: ");
                choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            character.ShowInfo();
                            break;

                        case "2":
                            Console.Write("Введите количество урона: ");
                            int damage = int.Parse(Console.ReadLine());
                            character.TakeDamage(damage);
                            Console.WriteLine("Персонаж получил урон.");
                            break;

                        case "3":
                            Console.Write("Введите количество лечения: ");
                            int heal = int.Parse(Console.ReadLine());
                            character.Heal(heal);
                            Console.WriteLine("Здоровье восстановлено.");
                            break;

                        case "4":
                            Console.Write("Введите количество опыта: ");
                            int expAmount = int.Parse(Console.ReadLine());
                            character.GainExperience(expAmount);
                            Console.WriteLine("Опыт начислен.");
                            break;

                        case "5":
                            Console.Write("Введите количество золота: ");
                            int goldAmount = int.Parse(Console.ReadLine());
                            character.AddGold(goldAmount);
                            Console.WriteLine("Золото начислено.");
                            break;

                        case "6":
                            Console.Write("Введите количество золота для траты: ");
                            int spendAmount = int.Parse(Console.ReadLine());
                            character.SpendGold(spendAmount);
                            Console.WriteLine("Золото потрачено.");
                            break;

                        case "0":
                            Console.WriteLine("Выход из программы.");
                            break;

                        default:
                            Console.WriteLine("Неизвестная команда.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }

            } while (choice != "0");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки персонажа: {ex.Message}");
        }
    }
}
