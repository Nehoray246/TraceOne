using System.Text;
using Client.Config;
using System.Net.Sockets;

namespace Client.Forms
{
    public partial class Form_signUp : Form
    {
        public Form_signUp()
        {
            InitializeComponent();
        }

        public string SendToServer(string message)
        {
            try
            {
                using (var client = new TcpClient(ConfigManager.Ip, ConfigManager.Port))
                using (var stream = client.GetStream())
                {
                    byte[] data = Encoding.UTF8.GetBytes(message + "\n");
                    stream.Write(data, 0, data.Length);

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
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        private void btn_SignUp_Click(object sender, EventArgs e)
        {
            string u = usertxt.Text.Trim();
            string p = passtxt.Text.Trim();

            string res = SendToServer($"REGISTER;{u};{p}");

            if (res == "REGISTERED")
                MessageBox.Show("✅ נרשמת בהצלחה!");
            else if (res == "EXISTS")
                MessageBox.Show("⚠️ שם המשתמש כבר קיים");
            else
                MessageBox.Show("⚠️ " + res);
        }
    }
}
