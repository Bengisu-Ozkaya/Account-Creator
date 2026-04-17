namespace Proje
{
    public partial class Form1 : Form
    {
        private DatabaseHelper db = new DatabaseHelper();

        public Form1()
        {
            InitializeComponent();
            db.CreateDatabase();
        }

        private void createAccountButton_Click(object sender, EventArgs e)
        {
            string name = nameTextBox.Text.Trim();
            string email = emailTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            // Verilerin boþ olup olmadýðýný kontrol et
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Lütfen tüm alanlarý doldurun.", "Uyarý");
                return;
            }

            //name kontrolü
            //if (name.Length < 3)
            //{
            //    MessageBox.Show("Kullanýcý adý en az 3 karakter olmalýdýr.", "Geçersiz Kullanýcý Adý");
            //    return;
            //}

            // Email kontrolü
            if (!email.EndsWith("@gmail.com") && !email.EndsWith("@hotmail.com"))
            {
                MessageBox.Show("Lütfen emailinizi doðru giriniz!", "Geçersiz Email");
                return;
            }

            // name ve email'in benzersiz olduðunu kontrol et
            if (db.DiffrentUsers(name, email))
            {
                MessageBox.Show("Bu kullanýcý adý veya email zaten alýnmýþ.", "Uyarý");
                return;
            }

            //password kontrolü
            if (password.Length < 6)
            {
                MessageBox.Show("Þifre en az 6 karakter olmalýdýr.", "Geçersiz Þifre");
                return;
            }

            bool basarili = db.SaveAccount(name, email, password);

            if (basarili)
                MessageBox.Show("Hesap baþarýyla oluþturuldu!", "Baþarýlý");
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }
    }
}
