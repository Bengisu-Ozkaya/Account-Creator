namespace Proje
{
    partial class Form2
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
            panel1 = new Panel();
            loginButton = new Button();
            txtPassword = new TextBox();
            signUpButton = new Button();
            txtLoginName = new TextBox();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveCaption;
            panel1.Controls.Add(loginButton);
            panel1.Controls.Add(signUpButton);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(txtLoginName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(419, 51);
            panel1.Name = "panel1";
            panel1.Size = new Size(523, 340);
            panel1.TabIndex = 1;
            // 
            // loginButton
            // 
            loginButton.Location = new Point(289, 257);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(178, 55);
            loginButton.TabIndex = 2;
            loginButton.Text = "Giriş Yap";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(229, 173);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(238, 31);
            txtPassword.TabIndex = 1;
            // 
            // signUpButton
            // 
            signUpButton.Location = new Point(32, 257);
            signUpButton.Name = "signUpButton";
            signUpButton.Size = new Size(239, 55);
            signUpButton.TabIndex = 3;
            signUpButton.Text = "Hesabın Yoksa Hesap Aç";
            signUpButton.UseVisualStyleBackColor = true;
            signUpButton.Click += signUpButton_Click;
            // 
            // txtLoginName
            // 
            txtLoginName.Location = new Point(229, 98);
            txtLoginName.Name = "txtLoginName";
            txtLoginName.Size = new Size(238, 31);
            txtLoginName.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(69, 173);
            label4.Name = "label4";
            label4.Size = new Size(95, 28);
            label4.TabIndex = 0;
            label4.Text = "Şifreniz: ";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(32, 84);
            label2.Name = "label2";
            label2.Size = new Size(132, 56);
            label2.TabIndex = 0;
            label2.Text = "Kullanıcı Adı\nveya E-Mail";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(156, 24);
            label1.Name = "label1";
            label1.Size = new Size(226, 32);
            label1.TabIndex = 0;
            label1.Text = "Hesabına Giriş Yap";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1274, 511);
            Controls.Add(panel1);
            Name = "Form2";
            Text = "Form2";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button loginButton;
        private TextBox txtPassword;
        private TextBox txtLoginName;
        private Label label4;
        private Label label2;
        private Label label1;
        private Button signUpButton;
    }
}