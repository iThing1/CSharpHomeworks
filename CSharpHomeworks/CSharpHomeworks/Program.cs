using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpHomeworks
{
    public static class GameHelper
    {
        public static void GetMonsterRankToColor(MonsterRank rank)
        {
            switch (rank)
            {
                case MonsterRank.None:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case MonsterRank.Normal:
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case MonsterRank.Rare:
                    Console.ForegroundColor = ConsoleColor.Blue;
                    break;
                case MonsterRank.Unique:
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    break;
                case MonsterRank.Legendary:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case MonsterRank.Ancient:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine($"[{rank.ToString()}]");
            Console.ResetColor();
        }

        public static void GetAttackTypeToIcon(AttackType type)
        {
            switch (type)
            {
                case AttackType.None:
                    Console.WriteLine("None");
                    break;
                case AttackType.Melee:
                    Console.WriteLine("⚔");
                    break;
                case AttackType.Magic:
                    Console.WriteLine("✨");
                    break;
                case AttackType.Chaos:
                    Console.WriteLine("🌀");
                    break;
            }
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;     // 특수문자 출력을 위해 사용
            FantasyMonster monster = new BlackDragon();

            monster.DisplayMonsterInfo();
        }
    }
}
