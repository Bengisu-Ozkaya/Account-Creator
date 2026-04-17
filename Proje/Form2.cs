using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Proje
{
    public partial class Form2 : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        public Form2()
        {
            InitializeComponent();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            string email = txtLoginName.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı");
                return;
            }

            if (db.LoginControl(email, password))
            {
                string userName = db.GetUserName(email, password);
                Form3 form3 = new Form3(userName);
                form3.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Email veya şifre hatalı!", "Giriş Başarısız");
            }
        }

        private void signUpButton_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
