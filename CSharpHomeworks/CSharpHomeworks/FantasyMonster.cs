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
        public string name;
        public MonsterRank rank;
        public AttackType type;
        public int cost;
        public int attack;
        public int maxHp;

        public MonsterStats(int id, string name, MonsterRank r, AttackType t, int c, int atk, int hp)
        {
            this.id = id;
            this.name = name;
            rank = r; type = t; cost = c; attack = atk; maxHp = hp;
        }
    }

    public class FantasyMonster
    {
        public MonsterStats Stats { get; protected set; }
        public int CurHp { get; protected set; }

        public FantasyMonster(MonsterStats stats)
        {
            Stats = stats;
            CurHp = stats.maxHp;
        }

        public void DisplayMonsterInfo()
        {
            Console.WriteLine("===============");
            GameHelper.GetMonsterRankToColor(Stats.rank);
            Console.Write($"{Stats.name}\ncost: {Stats.cost} ");
            GameHelper.GetAttackTypeToIcon(Stats.type);
            Console.WriteLine($"Atk {Stats.attack} / Hp {CurHp}");
            Console.WriteLine("===============");
        }
    }

    public class BlackDragon : FantasyMonster, IImmune
    {
        public BlackDragon() 
            : base(new MonsterStats(101, "블랙 드래곤", MonsterRank.Legendary, AttackType.Melee, 9, 12, 12)) { }

        public void ImmuneEffect()
        {
            Console.WriteLine("드래곤은 특수효과에 면역입니다.");
        }
    }

    public class Slime : FantasyMonster, ISplittable
    {
        public Slime()
            : base(new MonsterStats(501, "슬라임", MonsterRank.Normal, AttackType.Magic, 2, 1, 2)) { }


        public void SplittableEffect()
        {
            Console.WriteLine("슬라임이 분열한다!!");
        }
    }

    public class Gatekeeper : FantasyMonster
    {
        public Gatekeeper()
            : base(new MonsterStats(201, "문지기", MonsterRank.Unique, AttackType.Melee, 5, 4, 15)) { }
    }

    public class Troll : FantasyMonster
    {
        public Troll()
            : base(new MonsterStats(301, "트롤", MonsterRank.Rare, AttackType.Melee, 4, 7, 8)) { }
    }

    public class Dinosaur : FantasyMonster
    {
        public Dinosaur()
            : base(new MonsterStats(401, "공룡", MonsterRank.Ancient, AttackType.Melee, 10, 15, 20)) { }
    }

    public interface IImmune
    {
        public void ImmuneEffect();
    }

    public interface ISplittable
    {
        public void SplittableEffect();
    }
}
