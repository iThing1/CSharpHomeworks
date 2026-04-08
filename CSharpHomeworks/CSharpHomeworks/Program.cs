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

    public class DeckManager
    {
        private Dictionary<int, int> playerDeck = new Dictionary<int, int>();
        private const int MAX_CARD_COUNT = 3;

        public void AddCard(int id)
        {
            if (playerDeck.ContainsKey(id))
            {
                if (playerDeck[id] < MAX_CARD_COUNT)
                {
                    playerDeck[id]++;
                    Console.WriteLine($"[성공] ID {id} 카드를 추가했습니다. (현재 {playerDeck[id]}장)");
                    return;
                }
                Console.WriteLine($"[불가] ID {id}는 이미 최대치({MAX_CARD_COUNT}장)입니다.");
            }
            else
            {
                playerDeck.Add(id, 1);
                Console.WriteLine($"[성공] ID {id} 카드를 덱에 처음 등록했습니다. (현재 1장)");
            }
        }

        public void RemoveCard(int id)
        {
            if (playerDeck.ContainsKey(id))
            {
                playerDeck[id]--;
                Console.WriteLine($"[삭제] ID {id} 카드를 1장 제거했습니다. (남은 수량: {playerDeck[id]})");

                if (playerDeck[id] <= 0)
                {
                    playerDeck.Remove(id);
                    Console.WriteLine($"[알림] ID {id} 카드가 덱에서 완전히 제거되었습니다.");
                }
            }
            else
            {
                Console.WriteLine($"[오류] 덱에 ID {id} 카드가 존재하지 않습니다.");
            }
        }

        public void DisplayDeck()
        {
            Console.WriteLine("\n===== 현재 내 덱 상태 =====");
            if (playerDeck.Count == 0) Console.WriteLine("덱이 비어 있습니다.");

            foreach (var item in playerDeck)
            {
                Console.WriteLine($"ID: {item.Key} | 수량: {item.Value} / {MAX_CARD_COUNT}");
            }
            Console.WriteLine("==========================\n");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;     // 특수문자 출력을 위해 사용
            DeckManager myDeck = new DeckManager();

            myDeck.AddCard(101);
            myDeck.AddCard(101);
            myDeck.AddCard(101);
            myDeck.AddCard(101);

            myDeck.AddCard(501);
            myDeck.DisplayDeck();

            myDeck.RemoveCard(101);
            myDeck.DisplayDeck();
        }
    }
}
