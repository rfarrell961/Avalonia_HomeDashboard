using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace HomeDashboard.Models
{
    public class EnvironmentVariables
    {
        public static string ENVIRONMENT_FILE = "environment.json";

        public string? GoogleApiKey { get; set; }

        public EnvironmentVariables(string? googleApiKey)
        {
            GoogleApiKey = googleApiKey;
        }

        public void Save(string fileName)
        {
            string json = JsonSerializer.Serialize(this);
            File.WriteAllText(fileName, json);
        }

        public static EnvironmentVariables Load(string fileName)
        {
            string json = File.ReadAllText(fileName);
            return JsonSerializer.Deserialize<EnvironmentVariables>(json) ?? throw new Exception("Unable to deserialize environment variables");
        }
    }
}
