
using System;
using System.Collections.Generic;

namespace sem_1_lab_11_inventory_stacks;

public class ItemStack
{
    public string Item { get; private set; }
    public int Count { get; private set; }

    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item))
            throw new ArgumentException("Название предмета не может быть пустым.");

        if (count <= 0)
            throw new ArgumentException("Количество должно быть больше нуля.");

        Item = item;
        Count = count;
    }

    public static ItemStack operator +(ItemStack a, ItemStack b)
    {
        if (a.Item != b.Item)
            throw new InvalidOperationException("Нельзя объединять разные предметы.");

        return new ItemStack(a.Item, a.Count + b.Count);
    }

    public static ItemStack operator -(ItemStack stack, int count)
    {
        if (count <= 0 || count >= stack.Count)
            throw new ArgumentException("Недопустимое количество.");

        return new ItemStack(stack.Item, stack.Count - count);
    }

    public static bool operator ==(ItemStack? a, ItemStack? b)
    {
        if (ReferenceEquals(a, b))
            return true;

        if (a is null || b is null)
            return false;

        return a.Item == b.Item && a.Count == b.Count;
    }

    public static bool operator !=(ItemStack? a, ItemStack? b)
    {
        return !(a == b);
    }

    public override bool Equals(object? obj)
    {
        return obj is ItemStack other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Item, Count);
    }

    public List<ItemStack> Split(int parts)
    {
        if (parts <= 0 || parts > Count)
            throw new ArgumentException("Недопустимое количество частей.");

        List<ItemStack> result = new List<ItemStack>();

        int baseCount = Count / parts;
        int remainder = Count % parts;

        for (int i = 0; i < parts; i++)
        {
            int amount = baseCount;

            if (i == 0)
                amount += remainder;

            result.Add(new ItemStack(Item, amount));
        }

        return result;
    }

    public int MaxStackSize
    {
        get
        {
            return Item switch
            {
                "Факел" => 99,
                "Камень" => 999,
                "Железный слиток" => 999,
                _ => 999
            };
        }
    }

    public List<ItemStack> SplitWithOverflow(ItemStack other)
    {
        if (Item != other.Item)
            throw new InvalidOperationException("Разные предметы.");

        int total = Count + other.Count;
        int max = MaxStackSize;

        List<ItemStack> result = new List<ItemStack>();

        while (total > 0)
        {
            int amount = Math.Min(total, max);
            result.Add(new ItemStack(Item, amount));
            total -= amount;
        }

        return result;
    }

    public override string ToString()
    {
        return $"{Item} x{Count}";
    }
}
