namespace Client.Forms
{
    partial class Form_signUp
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
            label2 = new Label();
            label3 = new Label();
            usertxt = new TextBox();
            passtxt = new TextBox();
            btn_SignUp = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(27, 34);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 1;
            label2.Text = "User Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(29, 71);
            label3.Name = "label3";
            label3.Size = new Size(62, 15);
            label3.TabIndex = 2;
            label3.Text = "Password:";
            // 
            // usertxt
            // 
            usertxt.Location = new Point(103, 34);
            usertxt.Name = "usertxt";
            usertxt.Size = new Size(100, 23);
            usertxt.TabIndex = 3;
            // 
            // passtxt
            // 
            passtxt.Location = new Point(103, 71);
            passtxt.Name = "passtxt";
            passtxt.Size = new Size(100, 23);
            passtxt.TabIndex = 4;
            // 
            // btn_SignUp
            // 
            btn_SignUp.Location = new Point(92, 110);
            btn_SignUp.Name = "btn_SignUp";
            btn_SignUp.Size = new Size(75, 23);
            btn_SignUp.TabIndex = 5;
            btn_SignUp.Text = "Sign Up";
            btn_SignUp.UseVisualStyleBackColor = true;
            btn_SignUp.Click += btn_SignUp_Click;
            // 
            // Form_signUp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(253, 153);
            Controls.Add(btn_SignUp);
            Controls.Add(passtxt);
            Controls.Add(usertxt);
            Controls.Add(label3);
            Controls.Add(label2);
            Name = "Form_signUp";
            Text = "Sign Up";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox usertxt;
        private TextBox passtxt;
        private Button btn_SignUp;
    }
}