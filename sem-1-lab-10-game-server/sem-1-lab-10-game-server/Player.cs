using System;
using System.Collections.Generic;
using System.Text;

namespace sem_1_lab_10_game_server
{
    public class Player
    {
        public string Login { get; }
        public int Level { get; private set; }
        public int Health { get; private set; }
        public bool IsOnline { get; private set; }

        public Player(string login, int level, int health, bool isOnline)
        {
            Login = login;
            Level = level;
            Health = health;
            IsOnline = isOnline;
        }

        public void SetLevel(int level)
        {
            if (level > 0)
                Level = level;
        }

        public void SetHealth(int health)
        {
            if (health >= 0)
                Health = health;
        }

        public void SetOnline(bool isOnline)
        {
            IsOnline = isOnline;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Логин: {Login}");
            Console.WriteLine($"Уровень: {Level}");
            Console.WriteLine($"Здоровье: {Health}");
            Console.WriteLine($"Онлайн: {IsOnline}");
        }
    }
}
