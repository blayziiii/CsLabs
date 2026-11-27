using System;
using System.Collections.Generic;
using System.Text;

namespace sem_1_lab_09_rpg_character
{
    public class Character
    {
        public string Name { get; }
        public string CharacterClass { get; }
        public int MaxHealth { get; }
        public int Level { get; private set; }
        public int Experience { get; private set; }
        public int Gold { get; private set; }
        public int Strength { get; private set; }
        public int Defense { get; private set; }
        public int Health { get; private set; }
        public Character(
    string name,
    string characterClass,
    int maxHealth,
    int level,
    int experience,
    int gold,
    int strength,
    int defense)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя персонажа не может быть пустым.");
            }

            if (maxHealth <= 0)
            {
                throw new ArgumentException("Максимальное здоровье должно быть больше нуля.");
            }
            if (level < 1)
            {
                throw new ArgumentException("Уровень должен быть не меньше 1.");
            }

            if (experience < 0)
            {
                throw new ArgumentException("Опыт не может быть отрицательным.");
            }

            if (gold < 0)
            {
                throw new ArgumentException("Золото не может быть отрицательным.");
            }
            this.Name = name;
            CharacterClass = characterClass;
            MaxHealth = maxHealth;
            Level = level;
            Experience = experience;
            Gold = gold;
            Strength = strength;
            Defense = defense;
            Health = maxHealth;
        }
        public void Heal(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Количество восстанавливаемого здоровья должно быть больше нуля.");
            }

            Health += amount;

            if (Health > MaxHealth)
            {
                Health = MaxHealth;
            }
        }
        public void GainExperience(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Количество опыта должно быть больше нуля.");
            }

            Experience += amount;

            while (Experience >= 100)
            {
                Experience -= 100;
                Level++;
            }
        }
        public void TakeDamage(int damage)
        {
            if (damage < 0)
            {
                throw new ArgumentException("Урон не может быть отрицательным.");
            }

            Health -= damage;

            if (Health < 0)
                Health = 0;
        }
        public void Attack(Character target)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            int damage = Strength - target.Defense;

            if (damage < 1)
            {
                damage = 1;
            }

            target.TakeDamage(damage);
        }
        public void AddGold(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Количество золота должно быть больше нуля.");
            }

            Gold += amount;
        }
        public bool SpendGold(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Количество золота должно быть больше нуля.");
            }

            if (Gold < amount)
            {
                throw new InvalidOperationException("Недостаточно золота.");
            }

            Gold -= amount;
            return true;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Имя: {Name}");
            Console.WriteLine($"Класс: {CharacterClass}");
            Console.WriteLine($"Уровень: {Level}");
            Console.WriteLine($"Опыт: {Experience}");
            Console.WriteLine($"Здоровье: {Health}/{MaxHealth}");
            Console.WriteLine($"Золото: {Gold}");
            Console.WriteLine($"Сила: {Strength}");
            Console.WriteLine($"Защита: {Defense}");
        }
    }
}
