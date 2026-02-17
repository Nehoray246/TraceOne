using Newtonsoft.Json.Linq;

namespace Client.Config
{
    public static class ConfigManager
    {
        public static string Ip { get; private set; }
        public static int Port { get; private set; }

        static ConfigManager() 
        {
            try
            {
                string json = File.ReadAllText("config.json");
                JObject root = JObject.Parse(json);

                Ip = root["ip"]?.ToString() ?? "127.0.0.1";
                Port = int.Parse(root["port"]?.ToString() ?? "5000");
            }
            catch
            {
                Ip = "127.0.0.1";
                Port = 5000;
            }
        }
    }
}
