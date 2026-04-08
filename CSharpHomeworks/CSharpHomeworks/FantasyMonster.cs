using System;
using System.Collections.Generic;

namespace CSharpHomeworks
{
    public enum MonsterRank
    {
        None = 0,
        Normal,
        Rare,
        Unique,
        Legendary,
        Ancient,
        Counter
    }

    public class FantasyMonster
    {
        public string Name { get; protected set; } = string.Empty;
        public MonsterRank Rank { get; protected set; }
        public int Level { get; protected set; }

        public void DisplayMonsterInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Rank: {Rank}");
            Console.WriteLine($"Level: {Level}");
        }

        public virtual void LevelUp()
        {
            Console.WriteLine("Level Up!!");
        }
    }
}
