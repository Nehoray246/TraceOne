using System.IO;
using Newtonsoft.Json.Linq;

namespace Server.Config
{
    public static class appSettings
    {
        public static string Server { get; private set; }
        public static string UserId { get; private set; }
        public static string Password { get; private set; }
        public static string Database { get; private set; }
        public static string Port { get; private set; } = "5000";

        static appSettings()
        {
            try
            {
                string json = File.ReadAllText("appsettings.json");
                JObject root = JObject.Parse(json);

                Server = root["Database"]["Server"]?.ToString() ?? "localhost";
                UserId = root["Database"]["UserId"]?.ToString() ?? "root";
                Password = root["Database"]["Password"]?.ToString() ?? "552650ppoipA@";
                Database = root["Database"]["Database"]?.ToString() ?? "tracerone_db";
                Port = root["Server"]["Port"]?.ToString() ?? "5000";
            }
            catch
            {
                Server = "127.0.0.1";
                UserId = "root";
                Password = "552650ppoipA@";
                Database = "tracerone_db";
                Port = "5000";
            }
        }
    }
}
