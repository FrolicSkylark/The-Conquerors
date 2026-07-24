using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;
using TheConquerors.Client.Data.Excel;

namespace TheConquerors.Client.Data
{
    public class ResourceLoader : MonoBehaviour
    {
        private JsonSerializerSettings jsonSettings;

        private void Awake()
        {
            jsonSettings = new JsonSerializerSettings
            {
                MissingMemberHandling = MissingMemberHandling.Ignore
            };
            jsonSettings.Converters.Add(new StringEnumConverter());

            loadFromResources("Data/MapExcelConfigData", GameData.mapDataMap, x => x.id);
            loadFromResources("Data/BuildingExcelConfigData", GameData.buildingDataMap, x => x.id);
            loadFromResources("Data/ProjectileExcelConfigData", GameData.projectileDataMap, x => x.id);
            loadFromResources("Data/TroopExcelConfigData", GameData.troopDataMap, x => x.id);
            loadFromResources("Data/AreaExcelConfigData", GameData.areaDataMap, x => x.id);

            Debug.Log("All Game Data successfully loaded into memory!");
        }

        // Renamed and changed to use Resources.Load instead of System.IO.File
        public void loadFromResources<T>(string resourcePath, Dictionary<uint, T> targetMap, Func<T, uint> keySelector) where T : BaseExcel
        {
            // 1. Load the text file using Unity's Resource system
            TextAsset jsonFile = Resources.Load<TextAsset>(resourcePath);

            if (jsonFile == null)
            {
                Debug.LogError($"Config file not found in Resources folder at path: {resourcePath}");
                return;
            }

            string json = jsonFile.text;
            List<T> items = JsonConvert.DeserializeObject<List<T>>(json, jsonSettings);

            if (items == null)
            {
                Debug.LogError($"Failed to deserialize file: {resourcePath}");
                return;
            }

            targetMap.Clear();
            foreach (T item in items)
            {
                uint key = keySelector(item);
                targetMap[key] = item;
            }
        }
    }
}