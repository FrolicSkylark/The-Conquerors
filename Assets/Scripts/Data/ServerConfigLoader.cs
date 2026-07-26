using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace TheConquerors.Client.Data.Excel
{
    public static class ServerConfigLoader
    {
        private const string ConfigFileName = "ServerExcelConfigData.json";

        public static ServerConfig Load()
        {
            string configPath = Path.Combine(
                Application.streamingAssetsPath,
                ConfigFileName
            );

            Debug.Log($"[ServerConfig] Looking for config at: {configPath}");

            if (!File.Exists(configPath))
            {
                Debug.LogError($"[ServerConfig] Config file NOT FOUND at: {configPath}");
                return null;
            }

            try
            {
                string json = File.ReadAllText(configPath);

                Debug.Log($"[ServerConfig] JSON loaded:\n{json}");

                ServerConfig config = JsonConvert.DeserializeObject<ServerConfig>(json);

                if (config == null)
                {
                    Debug.LogError("[ServerConfig] Failed to deserialize config.");
                    return null;
                }

                Debug.Log($"[ServerConfig] Server IP: {config.serverIp}");
                Debug.Log($"[ServerConfig] Server Port: {config.serverPort}");

                return config;
            }
            catch (Exception e)
            {
                Debug.LogError($"[ServerConfig] Error loading config: {e}");
                return null;
            }
        }
    }
}