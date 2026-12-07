
using System;
using System.Collections.Generic;
using System.IO;
using sem_1_lab_11_inventory_stacks;

internal class Program
{
    static void Main()
    {
        List<ItemStack> stacks = LoadStacks("stacks.txt");

        while (true)
        {
            Console.WriteLine("\n1 - Создать стопку");
            Console.WriteLine("2 - Объединить стопки");
            Console.WriteLine("3 - Разделить стопку");
            Console.WriteLine("4 - Сравнить стопки");
            Console.WriteLine("5 - Показать все стопки");
            Console.WriteLine("0 - Выход");

            Console.Write("Выбор: ");
            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.Write("Название предмета: ");
                        string item = Console.ReadLine() ?? "";

                        Console.Write("Количество: ");
                        int count = int.Parse(Console.ReadLine()!);

                        stacks.Add(new ItemStack(item, count));
                        Console.WriteLine("Стопка создана.");
                        break;

                    case "2":
                        ShowStacks(stacks);

                        Console.Write("Номер первой стопки: ");
                        int a = int.Parse(Console.ReadLine()!);

                        Console.Write("Номер второй стопки: ");
                        int b = int.Parse(Console.ReadLine()!);

                        ItemStack combined = stacks[a - 1] + stacks[b - 1];

                        stacks.RemoveAt(Math.Max(a, b) - 1);
                        stacks.RemoveAt(Math.Min(a, b) - 1);
                        stacks.Add(combined);

                        Console.WriteLine(combined);
                        break;

                    case "3":
                        ShowStacks(stacks);

                        Console.Write("Номер стопки: ");
                        int index = int.Parse(Console.ReadLine()!);

                        Console.Write("На сколько частей разделить: ");
                        int parts = int.Parse(Console.ReadLine()!);

                        List<ItemStack> divided = stacks[index - 1].Split(parts);

                        stacks.RemoveAt(index - 1);
                        stacks.AddRange(divided);

                        ShowStacks(stacks);
                        break;

                    case "4":
                        ShowStacks(stacks);

                        Console.Write("Номер первой стопки: ");
                        int first = int.Parse(Console.ReadLine()!);

                        Console.Write("Номер второй стопки: ");
                        int second = int.Parse(Console.ReadLine()!);

                        Console.WriteLine(
                            stacks[first - 1] == stacks[second - 1]
                                ? "Стопки одинаковые."
                                : "Стопки разные.");

                        break;

                    case "5":
                        ShowStacks(stacks);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    static List<ItemStack> LoadStacks(string path)
    {
        List<ItemStack> stacks = new List<ItemStack>();

        foreach (string line in File.ReadAllLines(path))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split('|');

            stacks.Add(new ItemStack(
                parts[0],
                int.Parse(parts[1])));
        }

        return stacks;
    }

    static void ShowStacks(List<ItemStack> stacks)
    {
        for (int i = 0; i < stacks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {stacks[i]}");
        }
    }
}
