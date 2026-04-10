using System;
using System.Collections.Generic;

namespace BasicCSharp
{
    public enum ItemType
    {
        None,
        Potion,
        Weapon,
        Armor
    }

    public class CharacterData : IGameData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string SkillList { get; set; }
        public string BasicItemId { get; set; }
    }

    public class SkillData : IGameData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class ItemData : IGameData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public ItemType Type { get; set; }
        public int SellPrice { get; set; }
    }
}

