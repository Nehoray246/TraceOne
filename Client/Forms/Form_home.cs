namespace Client.Forms
{
    public partial class Form_home : Form
    {
        public Form_home()
        {
            InitializeComponent();
        }

        private void btnNewSimulation_Click(object sender, EventArgs e)
        {
            Form_simulation formS = new Form_simulation();
            formS.Show();
            this.Hide();
        }

        private void btnOpenProject_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "TracerOne Project (*.trace)|*.trace|JSON Files (*.json)|*.json|All Files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Form_simulation formS = new Form_simulation();
                    formS.LoadFromFile(ofd.FileName);
                    formS.Show();
                    this.Hide();
                }
            }
        }
    }
}
