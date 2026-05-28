using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace TheConquerors.Client.Data
{
    public class ResourceLoader
    {
        private readonly JsonSerializerSettings jsonSettings;

        public ResourceLoader()
        {
            jsonSettings = new JsonSerializerSettings
            {
                MissingMemberHandling = MissingMemberHandling.Ignore
            };

            jsonSettings.Converters.Add(new StringEnumConverter());

            loadFromFile("TheConquerors.Data/BuildingExcelConfigData.json", GameData.buildingDataMap, x => x.id);
            loadFromFile("TheConquerors.Data/ProjectileExcelConfigData.json", GameData.projectileDataMap, x => x.id);
            loadFromFile("TheConquerors.Data/TroopExcelConfigData.json", GameData.troopDataMap, x => x.id);
            loadFromFile("TheConquerors.Data/AreaExcelConfigData.json", GameData.areaDataMap, x => x.id);
        }

        public void loadFromFile<T>(string filePath, Dictionary<int, T> targetMap, Func<T, int> keySelector)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Config file not found: {filePath}");

            string json = File.ReadAllText(filePath);

            List<T> items = JsonConvert.DeserializeObject<List<T>>(json, jsonSettings);

            if (items == null)
                throw new Exception($"Failed to deserialize file: {filePath}");

            targetMap.Clear();

            foreach (T item in items)
            {
                int key = keySelector(item);
                targetMap[key] = item;
            }
        }
    }
}
