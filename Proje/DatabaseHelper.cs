using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace Proje
{
    public class DatabaseHelper
    {
        private string connectionString = "Data Source=hesaplar.db";

        public void CreateDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Kullanicilar (
            Id       INTEGER PRIMARY KEY AUTOINCREMENT,
            AdSoyad  TEXT NOT NULL,
            Email    TEXT NOT NULL UNIQUE,
            Sifre    TEXT NOT NULL,
            Tarih    TEXT DEFAULT CURRENT_TIMESTAMP
        )";
                using (var cmd = new SqliteCommand(sql, connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool SaveAccount(string adSoyad, string email, string sifre)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"INSERT INTO Kullanicilar (AdSoyad, Email, Sifre) 
                           VALUES (@AdSoyad, @Email, @Sifre)";
                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@AdSoyad", adSoyad);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Sifre", sifre);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
                return false;
            }
        }

        public bool DiffrentUsers(string adSoyad, string email)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT COUNT(*) FROM Kullanicilar WHERE AdSoyad = @AdSoyad OR Email = @Email";
                using (var cmd = new SqliteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@AdSoyad", adSoyad);
                    cmd.Parameters.AddWithValue("@Email", email);
                    long count = (long)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        public bool LoginControl(string emailOrUserName, string password)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string sql = @"SELECT COUNT(*) FROM Kullanicilar 
                       WHERE (Email = @Deger OR AdSoyad = @Deger) AND Sifre = @Sifre";
                using (var cmd = new SqliteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@Deger", emailOrUserName);
                    cmd.Parameters.AddWithValue("@Sifre", password);
                    long count = (long)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        public string GetUserName(string emailOrUserName, string sifre)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string sql = @"SELECT AdSoyad FROM Kullanicilar 
                       WHERE (Email = @Deger OR AdSoyad = @Deger) AND Sifre = @Sifre";
                using (var cmd = new SqliteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@Deger", emailOrUserName);
                    cmd.Parameters.AddWithValue("@Sifre", sifre);
                    return cmd.ExecuteScalar()?.ToString();
                }
            }
        }
    }
}
