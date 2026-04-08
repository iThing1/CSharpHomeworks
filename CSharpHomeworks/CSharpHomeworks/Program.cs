using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace CSharpHomeworks
{
    public class DeckManager
    {
        private Dictionary<int, int> playerDeck = new Dictionary<int, int>();
        private const int MAX_CARD_COUNT = 5;

        private Dictionary<int, FantasyMonster> monsterDataSheet;
        private HashSet<int> unlockedAchievements = new HashSet<int>();
        public DeckManager(Dictionary<int, FantasyMonster> dataSheet)
        {
            this.monsterDataSheet = dataSheet;
        }

        private void CheckAchievement(int id, int currentCount)
        {
            if (id == 101 && currentCount >= 3)
            {
                int achievementId = 7001;
                if (unlockedAchievements.Add(achievementId))
                {
                    GameHelper.PrintMessage("\n[업적 달성!] 전설의 용 군단: 블랙 드래곤 3장 수집 완료!", ConsoleColor.Yellow);
                }
            }

            if (unlockedAchievements.Add(1000))
            {
                GameHelper.PrintMessage("\n[업적 달성!] 첫 번째 동료: 덱에 카드를 처음으로 추가함!",ConsoleColor.Yellow);
            }
        }

        public void AddCard(int id)
        {
            if (!monsterDataSheet.TryGetValue(id, out FantasyMonster? monster))
            {
                Console.WriteLine($"[오류] ID {id}에 해당하는 몬스터 데이터가 존재하지 않습니다.");
                return;
            }

            string cardName = monster.Stats.name;
            if (playerDeck.ContainsKey(id))
            {
                if (playerDeck[id] < MAX_CARD_COUNT)
                {
                    playerDeck[id]++;
                    GameHelper.PrintMessage($"[성공] {cardName} 카드를 추가했습니다. (현재 {playerDeck[id]}장)", ConsoleColor.Green);
                    CheckAchievement(id, playerDeck[id]);
                    return;
                }
                GameHelper.PrintMessage($"[불가] {cardName}는 이미 최대치({MAX_CARD_COUNT}장)입니다.", ConsoleColor.Yellow);
            }
            else
            {
                playerDeck.Add(id, 1);
                Console.WriteLine($"[성공] {cardName} 카드를 덱에 처음 등록했습니다. (현재 1장)");
                CheckAchievement(id, 1);
            }
        }

        public void RemoveCard(int id)
        {
            if (monsterDataSheet == null || !monsterDataSheet.TryGetValue(id, out FantasyMonster? monster))
            {
                Console.WriteLine($"[오류] 데이터 시트에 ID {id} 정보가 없어 삭제할 이름을 알 수 없습니다.");
                return;
            }

            string cardName = monster.Stats.name;
            if (playerDeck.ContainsKey(id))
            {
                playerDeck[id]--;
                Console.WriteLine($"[삭제] {cardName} 카드를 1장 제거했습니다. (남은 수량: {playerDeck[id]})");

                if (playerDeck[id] <= 0)
                {
                    playerDeck.Remove(id);
                    Console.WriteLine($"[알림] {cardName} 카드가 덱에서 완전히 제거되었습니다.");
                }
            }
            else
            {
                Console.WriteLine($"[오류] 덱에 {cardName} 카드가 존재하지 않습니다.");
            }
        }

        public void DisplayDeck()
        {
            GameHelper.PrintLine(30, '=');
            GameHelper.PrintMessage("      현재 내 덱 상태      ");
            GameHelper.PrintLine(30, '=');
            if (playerDeck == null || playerDeck.Count == 0)
            {
                Console.WriteLine("덱이 비어 있습니다.");
                return;
            }

            foreach (var item in playerDeck)
            {
                int cardId = item.Key;
                int cardCount = item.Value;
                if (monsterDataSheet.TryGetValue(cardId, out FantasyMonster? monster))
                {
                    GameHelper.PrintRankWithColor(monster.Stats.rank);
                    Console.Write($"[{monster.Stats.id}]{monster.Stats.name} | 수량: {cardCount} / {MAX_CARD_COUNT} ");
                    GameHelper.GetAttackTypeToIcon(monster.Stats.type);
                }
                else
                {
                    Console.WriteLine($"Unknown Card (ID: {cardId}) | 수량: {cardCount} / {MAX_CARD_COUNT}");
                }
            }

            GameHelper.PrintLine(30, '=');
        }

        public void DisplayCardInMyDeck(int id)
        {
            if (!playerDeck.ContainsKey(id) || playerDeck[id] <= 0)
            {
                Console.WriteLine("내 덱에 없는 카드입니다.");
                return;
            }
                
            if (monsterDataSheet.TryGetValue(id, out FantasyMonster? monster))
            {
                monster.DisplayMonsterInfo();
                CheckSpecialEffect(monster);
            }
        }

        public void CheckSpecialEffect(FantasyMonster monster)
        {
            if (monster is IImmune immune) immune.ImmuneEffect();
            if (monster is ISplittable splittable) splittable.SplittableEffect();       
        }
    }

    public class SummonSystem
    {
        Random rand = new Random();
        private List<FantasyMonster> monsterPool;
        private Stack<(DateTime Time, FantasyMonster Monster)> drawLog = new Stack<(DateTime, FantasyMonster)>();

        public SummonSystem(List<FantasyMonster> list)
        {
            this.monsterPool = list;
        }

        public List<FantasyMonster> Summon(int count)
        {
            List<FantasyMonster> resultList = new List<FantasyMonster>();

            GameHelper.PrintLine(40, '=');
            Console.WriteLine($"✨{count}회 연속 소환을 시작합니다! ✨");
            GameHelper.PrintLine(40, '=');

            for (int i = 0; i < count; i++)
            {
                int index = rand.Next(0, monsterPool.Count);
                FantasyMonster selected = monsterPool[index];

                resultList.Add(selected);
                drawLog.Push((DateTime.Now, selected));

                Console.WriteLine($"{i + 1}회차: ");
                GameHelper.PrintRankWithColor(selected.Stats.rank);
                Console.Write($" {selected.Stats.name} ");
                GameHelper.GetAttackTypeToIcon(selected.Stats.type);

                Thread.Sleep(200);
            }

            return resultList;
        }

        public void ShowDrawLog()
        {
            if (drawLog.Count == 0)
            {
                Console.WriteLine("소환 기록이 없습니다.");
                return;
            }

            foreach (var log in drawLog)
            {
                Console.Write($"[{log.Time:HH:mm:ss}] ");
                GameHelper.PrintRankWithColor(log.Monster.Stats.rank);
                Console.WriteLine($" {log.Monster.Stats.name}");
            }
        }
    }

    internal class Program
    {
        public static void ShowTitle()
        {
            Console.Clear();
            GameHelper.PrintLine(40, '=');
            Console.WriteLine("        몬스터 카드 관리 시스템         ");
            GameHelper.PrintLine(40, '=');
            Console.WriteLine(" 1. 몬스터 랜덤 소환 (Summon)");
            Console.WriteLine(" 2. 내 덱 확인 및 상세 조회");
            Console.WriteLine(" 3. 최근 소환 기록 확인 (Stack)");
            Console.WriteLine(" 4. 내 덱에서 카드 제거");
            Console.WriteLine(" 0. 프로그램 종료");
            GameHelper.PrintLine(40, '=');
            Console.Write("메뉴를 선택하세요: ");
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;     // 특수문자 출력을 위해 사용
            Dictionary<int, FantasyMonster> testSheet = new Dictionary<int, FantasyMonster>();
            List<FantasyMonster> monsterPool = new List<FantasyMonster>()
            {
                new BlackDragon(), new Slime(), new Gatekeeper(), new Troll(), new Dinosaur()
            };

            foreach (var monster in monsterPool)
            {
                testSheet.Add(monster.Stats.id, monster);
            }

            DeckManager myDeck = new DeckManager(testSheet);
            SummonSystem summoner = new SummonSystem(monsterPool);



            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                ShowTitle();

                int menuChoice = GameHelper.CheckInputIsNumber(Console.ReadLine(), 0, 4);
                if (menuChoice == -1) continue;

                switch (menuChoice)
                {
                    case 1:
                        Console.Write("\n몇 회 소환하시겠습니까? (1~10): ");
                        int count = GameHelper.CheckInputIsNumber(Console.ReadLine(), 1, 10);
                        if (count != -1)
                        {
                            var results = summoner.Summon(count);
                            foreach (var m in results) myDeck.AddCard(m.Stats.id);
                        }
                        GameHelper.WaitForKey();
                        break;
                    case 2:
                        myDeck.DisplayDeck();
                        Console.Write("상세 조회할 ID 입력 (취소는 0): ");
                        int searchID = GameHelper.CheckInputIsNumber(Console.ReadLine(), 0, 999);
                        if (searchID == -1) continue;
                        myDeck.DisplayCardInMyDeck(searchID);
                        GameHelper.WaitForKey();
                        break;
                    case 3: 
                        summoner.ShowDrawLog();
                        GameHelper.WaitForKey();
                        break;
                    case 4:
                        myDeck.DisplayDeck();
                        Console.Write("제거할 ID 입력: ");
                        int removeID = GameHelper.CheckInputIsNumber(Console.ReadLine(), 0, 999);
                        if (removeID == -1) continue;
                        myDeck.RemoveCard(removeID);
                        GameHelper.WaitForKey();
                        break;
                    case 0:
                        GameHelper.PrintMessage("\n게임을 종료합니다. 이용해주셔서 감사합니다!", ConsoleColor.Cyan);
                        isRunning = false;
                        break;
                }
            }
        }
    }
}
