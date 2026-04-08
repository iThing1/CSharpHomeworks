using System;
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

        public static void PrintMessage(string message, ConsoleColor color = ConsoleColor.White)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void PrintLine(int length = 40, char symbol = '=')
        {
            Console.WriteLine(new string(symbol, length));
        }

        public static int CheckInputIsNumber(string? input, int min, int max)
        {
            if (string.IsNullOrWhiteSpace(input) || !int.TryParse(input, out int number))
            {
                Console.WriteLine("[System] 올바른 숫자를 입력해주세요.");
                Console.ReadKey();
                return -1;
            }

            if (number < min || number > max)
            {
                Console.WriteLine($"[System] {min}~{max} 사이의 숫자를 입력해주세요.");
                Console.ReadKey();
                return -1;
            }

            return number;
        }

        public static void WaitForKey()
        {
            Console.WriteLine("\n아무 키나 누르면 메뉴로 돌아갑니다.");
            Console.ReadKey();
        }
    }
}
