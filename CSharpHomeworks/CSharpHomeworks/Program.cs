namespace CSharpHomeworks
{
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

        }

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
                Console.Write($"[{rank.ToString()}]");
                Console.ResetColor();
            }
        }

        internal class Program
        {
            static void Main(string[] args)
            {

            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            
        }
    }
}
