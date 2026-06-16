using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;
using TheConquerors.Client.Data.Excel;

namespace TheConquerors.Client.Data
{
    public class ResourceLoader : MonoBehaviour
    {
        private readonly JsonSerializerSettings jsonSettings;

        public ResourceLoader()
        {
            jsonSettings = new JsonSerializerSettings
            {
                MissingMemberHandling = MissingMemberHandling.Ignore
            };

            jsonSettings.Converters.Add(new StringEnumConverter());

            loadFromFile("Assets\\Resources\\Data\\MapExcelConfigData.json", GameData.mapDataMap, x => x.id);
            loadFromFile("Assets\\Resources\\Data\\BuildingExcelConfigData.json", GameData.buildingDataMap, x => x.id);
            loadFromFile("Assets\\Resources\\Data\\ProjectileExcelConfigData.json", GameData.projectileDataMap, x => x.id);
            loadFromFile("Assets\\Resources\\Data\\TroopExcelConfigData.json", GameData.troopDataMap, x => x.id);
            loadFromFile("Assets\\Resources\\Data\\AreaExcelConfigData.json", GameData.areaDataMap, x => x.id);
        }

        public void loadFromFile<T>(string filePath, Dictionary<uint, T> targetMap, Func<T, uint> keySelector) where T : BaseExcel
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
                uint key = keySelector(item);
                targetMap[key] = item;
            }
        }
    }
}
