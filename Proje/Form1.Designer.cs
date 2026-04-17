namespace Proje
{
    partial class Form1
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
            panel1 = new Panel();
            createAccountButton = new Button();
            passwordTextBox = new TextBox();
            emailTextBox = new TextBox();
            nameTextBox = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button1 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveCaption;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(createAccountButton);
            panel1.Controls.Add(passwordTextBox);
            panel1.Controls.Add(emailTextBox);
            panel1.Controls.Add(nameTextBox);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(381, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(515, 378);
            panel1.TabIndex = 0;
            // 
            // createAccountButton
            // 
            createAccountButton.Location = new Point(280, 296);
            createAccountButton.Name = "createAccountButton";
            createAccountButton.Size = new Size(190, 54);
            createAccountButton.TabIndex = 2;
            createAccountButton.Text = "Hesap Oluştur";
            createAccountButton.UseVisualStyleBackColor = true;
            createAccountButton.Click += createAccountButton_Click;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(232, 232);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(238, 31);
            passwordTextBox.TabIndex = 1;
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(232, 170);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.Size = new Size(238, 31);
            emailTextBox.TabIndex = 1;
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(232, 98);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(238, 31);
            nameTextBox.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(103, 232);
            label4.Name = "label4";
            label4.Size = new Size(114, 32);
            label4.TabIndex = 0;
            label4.Text = "Şifreniz: ";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(103, 167);
            label3.Name = "label3";
            label3.Size = new Size(94, 32);
            label3.TabIndex = 0;
            label3.Text = "E-Mail:";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(17, 95);
            label2.Name = "label2";
            label2.Size = new Size(200, 32);
            label2.TabIndex = 0;
            label2.Text = "Kullanıcı Adınız:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(156, 23);
            label1.Name = "label1";
            label1.Size = new Size(176, 32);
            label1.TabIndex = 0;
            label1.Text = "Hesap Oluştur";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.Location = new Point(17, 296);
            button1.Name = "button1";
            button1.Size = new Size(243, 54);
            button1.TabIndex = 3;
            button1.Text = "Hesabın Varsa Giriş Yap";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1316, 463);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label3;
        private Label label2;
        private Button createAccountButton;
        private TextBox emailTextBox;
        private TextBox nameTextBox;
        private TextBox passwordTextBox;
        private Label label4;
        private Button button1;
    }
}
