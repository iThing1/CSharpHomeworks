using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BasicCSharp;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BasicCSharp
{
    public interface IGameData
    {
        string Id { get; }
    }

    public class GameDataManager
    {
        private static GameDataManager _instance;
        public static GameDataManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GameDataManager();
                }
                return _instance;
            }
        }

        public Dictionary<string, CharacterData> CharacterDataList { get; private set; }
        public Dictionary<string, SkillData> SkillDataList { get; private set; }
        public Dictionary<string, ItemData> ItemDataList { get; private set; }

        private GameDataManager()
        {
            CharacterDataList = new Dictionary<string, CharacterData>();
            SkillDataList = new Dictionary<string, SkillData>();
            ItemDataList = new Dictionary<string, ItemData>();
        }

        private Dictionary<string, T> LoadData<T>(string jsonPath) where T : IGameData
        {
            if (!File.Exists(jsonPath))
            {
                Console.WriteLine($"[Error] 파일을 찾을 수 없습니다: {jsonPath}");
                return new Dictionary<string, T>();
            }

            try
            {
                string jsonString = File.ReadAllText(jsonPath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new JsonStringEnumConverter() }
                };
                var dataList = JsonSerializer.Deserialize<List<T>>(jsonString, options);

                if (dataList != null)
                {
                    Console.WriteLine($"{typeof(T).Name} 데이터를 {dataList.Count}개 로드했습니다.");
                    return dataList.ToDictionary(item => item.Id);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{typeof(T).Name} JSON 로드 오류] {ex.Message}");
            }

            return new Dictionary<string, T>();
        }

        public void LoadSkillData(string jsonPath)
        {
            SkillDataList = LoadData<SkillData>(jsonPath);
        }

        public void LoadCharacterData(string jsonPath)
        {
            CharacterDataList = LoadData<CharacterData>(jsonPath);
        }

        public CharacterData GetCharacter(string id)
        {
            if (CharacterDataList == null || string.IsNullOrEmpty(id)) return null;

            return CharacterDataList.TryGetValue(id, out var item) ? item : null;
        }

        public SkillData GetSkill(string id)
        {
            if (SkillDataList == null || string.IsNullOrEmpty(id)) return null;

            return SkillDataList.TryGetValue(id, out var item) ? item : null;
        }

        public void LoadItemData(string jsonPath)
        {
            ItemDataList = LoadData<ItemData>(jsonPath);
        }

        public ItemData GetItem(string id)
        {
            if (ItemDataList == null || string.IsNullOrEmpty(id)) return null;

            return ItemDataList.TryGetValue(id, out var item) ? item : null;
        }

    }
}
