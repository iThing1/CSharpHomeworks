using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCSharp
{
    public static class GameDataTester
    {
        public static void StartDataTest()
        {
            GameUtil.LoadFullData();

            var myHero = GameDataManager.Instance.GetCharacter("character_hellena_01");

            if (myHero != null)
            {
                Console.WriteLine($"로드된 캐릭터 이름: {myHero.Name}");
            }

            if (myHero.SkillList != string.Empty)
            {
                string[] skillNameList = myHero.SkillList.Split(',');
                foreach (string skillName in skillNameList)
                {
                    var skillData = GameDataManager.Instance.GetSkill(skillName);
                    if (skillData != null)
                    {
                        Console.WriteLine($"로드된 캐릭터: {myHero.Name}는 {skillData.Name}을 갖고 있다!");
                    }
                }
            }

            if (myHero.BasicItemId != string.Empty)
            {
                string[] BasicItemList = myHero.BasicItemId.Split(',');
                Console.WriteLine($"[{myHero.Name}]의 시작 아이템");
                foreach (string itemName in BasicItemList)
                {
                    var itemData = GameDataManager.Instance.GetItem(itemName);
                    if (itemData != null)
                    {
                        Console.WriteLine($"> {itemData.Name}");
                    }
                }
            }

            var allItems = GameDataManager.Instance.ItemDataList.Values;

            if (allItems.Count != 0)
            {
                foreach (var item in allItems)
                {
                    Console.WriteLine($"ID: {item.Id,-15}\t | 이름: {item.Name, -15}\t | 타입: {item.Type, 8}\t | 가격: {item.SellPrice}G");
                }
            }
        }   
    }
}
