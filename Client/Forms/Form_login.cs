using System.Text;
using Client.Config;
using System.Net.Sockets;

namespace Client.Forms
{
    public partial class Form_login : Form
    {
        public Form_login()
        {
            InitializeComponent();
        }

        public string SendToServer(string message)
        {
            try
            {
                using (var client = new TcpClient(ConfigManager.Ip, ConfigManager.Port)) // אם השרת באותו מחשב
                using (var stream = client.GetStream())
                {
                    // שולחים הודעה שמסתיימת ב-\n
                    byte[] data = Encoding.UTF8.GetBytes(message + "\n");
                    stream.Write(data, 0, data.Length);

                    // קוראים תשובה עד \n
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

        private void login_button_Click(object sender, EventArgs e)
        {
            string u = usertxt.Text.Trim();
            string p = passtxt.Text.Trim();

            string res = SendToServer($"LOGIN;{u};{p}");

            if (res == "SUCCESS")
            {
                MessageBox.Show("✅ התחברת בהצלחה!");
                Form_home home = new Form_home();
                home.Show();
                Hide();
            }
            else if (res == "FAIL")
            {
                MessageBox.Show("❌ שם משתמש או סיסמה לא נכונים");
            }
            else
            {
                MessageBox.Show("⚠️ " + res);
            }
        }

        private void showpass_CheckedChanged(object sender, EventArgs e)
        {
            passtxt.UseSystemPasswordChar = !showpass.Checked;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form_signUp form = new Form_signUp();
            form.Show();
            Hide();
        }
    }

}
