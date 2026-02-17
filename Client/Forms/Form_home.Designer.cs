namespace Client.Forms
{
    partial class Form_home
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelRecent = new Panel();
            lblSubtitle = new Label();
            lbTitle = new Label();
            PanelMain = new Panel();
            btnOpenProject = new Button();
            btnNewSimulation = new Button();
            panelRecent.SuspendLayout();
            PanelMain.SuspendLayout();
            SuspendLayout();
            // 
            // panelRecent
            // 
            panelRecent.BackColor = Color.FromArgb(24, 34, 53);
            panelRecent.Controls.Add(lblSubtitle);
            panelRecent.Controls.Add(lbTitle);
            panelRecent.Dock = DockStyle.Top;
            panelRecent.Location = new Point(0, 0);
            panelRecent.Name = "panelRecent";
            panelRecent.Size = new Size(884, 140);
            panelRecent.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.LightGray;
            lblSubtitle.Location = new Point(22, 65);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(212, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Smart Network Simulation Platform";
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTitle.ForeColor = Color.White;
            lbTitle.Location = new Point(20, 25);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(65, 15);
            lbTitle.TabIndex = 0;
            lbTitle.Text = "TracerOne";
            // 
            // PanelMain
            // 
            PanelMain.Controls.Add(btnOpenProject);
            PanelMain.Controls.Add(btnNewSimulation);
            PanelMain.Dock = DockStyle.Fill;
            PanelMain.Location = new Point(0, 140);
            PanelMain.Name = "PanelMain";
            PanelMain.Size = new Size(884, 421);
            PanelMain.TabIndex = 1;
            // 
            // btnOpenProject
            // 
            btnOpenProject.BackColor = Color.FromArgb(42, 52, 70);
            btnOpenProject.FlatAppearance.BorderSize = 0;
            btnOpenProject.FlatStyle = FlatStyle.Flat;
            btnOpenProject.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOpenProject.ForeColor = Color.White;
            btnOpenProject.Location = new Point(241, 191);
            btnOpenProject.Name = "btnOpenProject";
            btnOpenProject.Size = new Size(420, 55);
            btnOpenProject.TabIndex = 1;
            btnOpenProject.Text = "Open Project";
            btnOpenProject.UseVisualStyleBackColor = false;
            btnOpenProject.Click += btnOpenProject_Click;
            // 
            // btnNewSimulation
            // 
            btnNewSimulation.BackColor = Color.FromArgb(30, 136, 229);
            btnNewSimulation.FlatAppearance.BorderSize = 0;
            btnNewSimulation.FlatStyle = FlatStyle.Flat;
            btnNewSimulation.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNewSimulation.ForeColor = Color.White;
            btnNewSimulation.Location = new Point(241, 116);
            btnNewSimulation.Name = "btnNewSimulation";
            btnNewSimulation.Size = new Size(420, 60);
            btnNewSimulation.TabIndex = 0;
            btnNewSimulation.Text = "New Simulation";
            btnNewSimulation.UseVisualStyleBackColor = false;
            btnNewSimulation.Click += btnNewSimulation_Click;
            // 
            // Form_home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 24, 38);
            ClientSize = new Size(884, 561);
            Controls.Add(PanelMain);
            Controls.Add(panelRecent);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form_home";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Home";
            panelRecent.ResumeLayout(false);
            panelRecent.PerformLayout();
            PanelMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelRecent;
        private Label lbTitle;
        private Label lblSubtitle;
        private Panel PanelMain;
        private Button btnNewSimulation;
        private Button btnOpenProject;
    }
}