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

    public enum AttackType
    {
        None,
        Melee,
        Magic,
        Chaos
    }

    public class FantasyMonster
    {  
        public string Name { get; protected set; } = string.Empty;
        public MonsterRank Rank { get; protected set; }
        public int Cost { get; protected set; }
        public AttackType atkType { get; protected set; }
        public int Atk { get; protected set; }
        public int MaxHp { get; protected set; }
        public int CurHp { get; protected set; }

        public void DisplayMonsterInfo()
        {
            Console.WriteLine("===============");
            GameHelper.GetMonsterRankToColor(Rank);
            Console.Write($"{Name}\ncost: {Cost} ");
            GameHelper.GetAttackTypeToIcon(atkType);
            Console.WriteLine($"Atk {Atk} / Hp {CurHp}");
            Console.WriteLine("===============");
        }
    }

    public class BlackDragon : FantasyMonster, Immune
    {
        public BlackDragon() 
        {
            Name = "블랙 드래곤";
            Rank = MonsterRank.Legendary;
            Cost = 9;
            atkType = AttackType.Melee;
            Atk = 12;
            MaxHp = 12;
            CurHp = MaxHp;
        }

        public void ImmuneEffect()
        {
            Console.WriteLine("드래곤은 특수효과에 면역입니다.");
        }
    }

    public interface Immune
    {
        public void ImmuneEffect();
    }
}
