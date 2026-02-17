using System;
using System.Net;
using System.Text;
using System.Net.Sockets;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();
            Console.WriteLine("🚀 TracerOne Server listening on 0.0.0.0:5000");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                _ = Task.Run(() => HandleClient(client));
            }
        }

        static void HandleClient(TcpClient client)
        {
            string ep = client.Client.RemoteEndPoint?.ToString() ?? "unknown";
            Console.WriteLine("👤 Connected: " + ep);

            try
            {
                using (client)
                using (var stream = client.GetStream())
                {
                    string msg = ReadLine(stream);  // קורא עד '\n'
                    Console.WriteLine($"📩 [{ep}] {msg}");

                    string response = HandleMessage(msg);
                    byte[] resp = Encoding.UTF8.GetBytes(response + "\n");
                    stream.Write(resp, 0, resp.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ [{ep}] {ex.Message}");
            }
            finally
            {
                Console.WriteLine("👋 Disconnected: " + ep);
            }
        }

        static string ReadLine(NetworkStream stream)
        {
            var sb = new StringBuilder();
            byte[] buf = new byte[1024];
            while (true)
            {
                int n = stream.Read(buf, 0, buf.Length);
                if (n == 0) break;
                sb.Append(Encoding.UTF8.GetString(buf, 0, n));
                int nl = sb.ToString().IndexOf('\n');
                if (nl >= 0) return sb.ToString().Substring(0, nl).TrimEnd('\r');
            }
            return sb.ToString();
        }

        static string HandleMessage(string msg)
        {
            if (string.IsNullOrWhiteSpace(msg)) return "ERR:EMPTY";

            string[] parts = msg.Split(';');
            if (parts.Length < 3) return "ERR:FORMAT";

            string command = parts[0].Trim().ToUpperInvariant(); // LOGIN / REGISTER
            string username = parts[1].Trim();
            string password = parts[2].Trim();

            string connStr = $"server=" + Config.appSettings.Server + ";" +
                                "uid=" + Config.appSettings.UserId + ";" +
                                "pwd=" + Config.appSettings.Password + ";" +
                                "database=" + Config.appSettings.Database + ";";

            try
            {
                using (var conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    if (command == "REGISTER")
                    {
                        // בדוק אם קיים
                        const string existsQ = "SELECT 1 FROM `users` WHERE `users`=@u LIMIT 1;";
                        using (var check = new MySqlCommand(existsQ, conn))
                        {
                            check.Parameters.AddWithValue("@u", username);
                            var ex = check.ExecuteScalar();
                            if (ex != null) return "EXISTS";
                        }

                        // צור hash עם BCrypt (salt מובנה)
                        string hash = BCrypt.Net.BCrypt.HashPassword(password);

                        const string ins = "INSERT INTO `users` (`users`,`password`) VALUES (@u,@p);";
                        using (var insCmd = new MySqlCommand(ins, conn))
                        {
                            insCmd.Parameters.AddWithValue("@u", username);
                            insCmd.Parameters.AddWithValue("@p", hash);
                            insCmd.ExecuteNonQuery();
                        }

                        Console.WriteLine("✓ REGISTERED " + username);
                        return "REGISTERED";
                    }
                    else if (command == "LOGIN")
                    {
                        const string q = "SELECT `password` FROM `users` WHERE `users`=@u LIMIT 1;";
                        using (var cmd = new MySqlCommand(q, conn))
                        {
                            cmd.Parameters.AddWithValue("@u", username);
                            var result = cmd.ExecuteScalar();
                            if (result == null)
                            {
                                Console.WriteLine("✗ LOGIN FAIL (no user) " + username);
                                return "FAIL";
                            }

                            string storedHash = result.ToString();

                            bool ok = false;
                            try
                            {
                                ok = BCrypt.Net.BCrypt.Verify(password, storedHash);
                            }
                            catch
                            {
                                ok = false;
                            }

                            Console.WriteLine(ok ? "✓ LOGIN OK " + username : "✗ LOGIN FAIL " + username);
                            return ok ? "SUCCESS" : "FAIL";
                        }
                    }
                    else
                    {
                        return "ERR:CMD";
                    }
                }
            }
            catch (MySqlException mex)
            {
                Console.WriteLine("DB ERR: " + mex.Message);
                return "ERR:DB";
            }
            catch (Exception ex)
            {
                Console.WriteLine("SRV ERR: " + ex.Message);
                return "ERR:SRV";
            }
        }
    }
}
