namespace Client.Forms
{
    partial class Form_login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            login_button = new Button();
            label1 = new Label();
            label2 = new Label();
            usertxt = new TextBox();
            passtxt = new TextBox();
            showpass = new CheckBox();
            linkLabel1 = new LinkLabel();
            label3 = new Label();
            SuspendLayout();
            // 
            // login_button
            // 
            login_button.Location = new Point(66, 191);
            login_button.Name = "login_button";
            login_button.Size = new Size(188, 44);
            login_button.TabIndex = 0;
            login_button.Text = "login";
            login_button.UseVisualStyleBackColor = true;
            login_button.Click += login_button_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(31, 82);
            label1.Name = "label1";
            label1.Size = new Size(72, 15);
            label1.TabIndex = 1;
            label1.Text = "User Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(33, 123);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 2;
            label2.Text = "Password:";
            // 
            // usertxt
            // 
            usertxt.Location = new Point(111, 82);
            usertxt.Name = "usertxt";
            usertxt.Size = new Size(134, 23);
            usertxt.TabIndex = 3;
            // 
            // passtxt
            // 
            passtxt.Location = new Point(111, 123);
            passtxt.Name = "passtxt";
            passtxt.Size = new Size(134, 23);
            passtxt.TabIndex = 4;
            passtxt.UseSystemPasswordChar = true;
            // 
            // showpass
            // 
            showpass.AutoSize = true;
            showpass.Location = new Point(111, 152);
            showpass.Name = "showpass";
            showpass.Size = new Size(107, 19);
            showpass.TabIndex = 5;
            showpass.Text = "show password";
            showpass.UseVisualStyleBackColor = true;
            showpass.CheckedChanged += showpass_CheckedChanged;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(94, 248);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(148, 15);
            linkLabel1.TabIndex = 6;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "dont have account sign up";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F);
            label3.Location = new Point(111, 20);
            label3.Name = "label3";
            label3.Size = new Size(95, 25);
            label3.TabIndex = 7;
            label3.Text = "Welcome!";
            // 
            // Form_login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(308, 289);
            Controls.Add(label3);
            Controls.Add(linkLabel1);
            Controls.Add(showpass);
            Controls.Add(passtxt);
            Controls.Add(usertxt);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(login_button);
            Name = "Form_login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login Page";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button login_button;
        private Label label1;
        private Label label2;
        private TextBox usertxt;
        private TextBox passtxt;
        private CheckBox showpass;
        private LinkLabel linkLabel1;
        private Label label3;
    }
}
