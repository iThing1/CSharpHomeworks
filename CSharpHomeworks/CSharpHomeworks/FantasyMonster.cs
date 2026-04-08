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

    public struct MonsterStats
    {
        public int id;
        public MonsterRank rank;
        public AttackType type;
        public int cost;
        public int attack;
        public int maxHp;

        public MonsterStats(int id, MonsterRank r, AttackType t, int c, int atk, int hp)
        {
            this.id = id;
            rank = r; type = t; cost = c; attack = atk; maxHp = hp;
        }
    }

    public class FantasyMonster
    {
        public string Name { get; protected set; } = string.Empty;
        public MonsterStats Stats { get; protected set; }
        public int CurHp { get; protected set; }

        public FantasyMonster(string name, MonsterStats stats)
        {
            Name = name;
            Stats = stats;
            CurHp = stats.maxHp;
        }

        public void DisplayMonsterInfo()
        {
            Console.WriteLine("===============");
            GameHelper.GetMonsterRankToColor(Stats.rank);
            Console.Write($"{Name}\ncost: {Stats.cost} ");
            GameHelper.GetAttackTypeToIcon(Stats.type);
            Console.WriteLine($"Atk {Stats.attack} / Hp {CurHp}");
            Console.WriteLine("===============");
        }
    }

    public class BlackDragon : FantasyMonster, Immune
    {
        public BlackDragon() : base("블랙 드래곤", new MonsterStats())
        {
            Stats = new MonsterStats(101, MonsterRank.Legendary, AttackType.Melee, 9, 12, 12);
            CurHp = Stats.maxHp;
        }

        public void ImmuneEffect()
        {
            Console.WriteLine("드래곤은 특수효과에 면역입니다.");
        }
    }

    public class Slime : FantasyMonster, ISplittable
    {
        public Slime() : base("슬라임", new MonsterStats())
        {
            Stats = new MonsterStats(501, MonsterRank.Normal, AttackType.Magic, 2, 1, 2);
            CurHp = Stats.maxHp;
        }

        public void SplittableEffect()
        {
            Console.WriteLine("슬라임이 분열한다!!");
        }
    }

    public interface Immune
    {
        public void ImmuneEffect();
    }

    public interface ISplittable
    {
        public void SplittableEffect();
    }
}
