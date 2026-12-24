using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace Gym_and_Fitness_Club_Management_System_1
{
    // Login check. The database keeps only the SALT and the HASH, never the password.
    public static class Auth
    {
        public static bool CheckLogin(string userName, string password)
        {
            EnsureUsersTable();

            using (SqlConnection con = new SqlConnection(Db.ConnStr))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT PasswordSalt, PasswordHash FROM Users WHERE UserName = @user", con);
                adapter.SelectCommand.Parameters.AddWithValue("@user", userName);

                DataTable table = new DataTable();
                adapter.Fill(table);
                if (table.Rows.Count == 0) return false;

                byte[] salt = Convert.FromBase64String(table.Rows[0]["PasswordSalt"].ToString());
                return Hash(password, salt) == table.Rows[0]["PasswordHash"].ToString();
            }
        }

        // Sets a new password if the username and secret word are correct
        public static bool ResetPassword(string userName, string secretWord, string newPassword)
        {
            EnsureUsersTable();

            DataTable table = Db.Query("SELECT UserName, AnswerSalt, AnswerHash FROM Users");
            foreach (DataRow row in table.Rows)
            {
                if (row["UserName"].ToString() != userName) continue;

                byte[] oldSalt = Convert.FromBase64String(row["AnswerSalt"].ToString());
                if (Hash(secretWord, oldSalt) != row["AnswerHash"].ToString()) return false;

                byte[] salt = new byte[16];
                using (RNGCryptoServiceProvider random = new RNGCryptoServiceProvider())
                {
                    random.GetBytes(salt);      // a new random salt for the new password
                }

                Db.Run("UPDATE Users SET PasswordSalt = @salt, PasswordHash = @hash WHERE UserName = @user",
                    new SqlParameter("@salt", Convert.ToBase64String(salt)),
                    new SqlParameter("@hash", Hash(newPassword, salt)),
                    new SqlParameter("@user", userName));
                return true;
            }
            return false;
        }

        // PBKDF2: mixes the password with the salt 10000 times
        private static string Hash(string password, byte[] salt)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000))
            {
                return Convert.ToBase64String(pbkdf2.GetBytes(32));
            }
        }

        // Creates the Users table and the first user if they are not there yet
        private static void EnsureUsersTable()
        {
            Db.Run("IF OBJECT_ID('Users') IS NULL CREATE TABLE Users (" +
                   "UserId INT IDENTITY(1,1) PRIMARY KEY, UserName VARCHAR(50) NOT NULL UNIQUE, " +
                   "PasswordSalt VARCHAR(50) NOT NULL, PasswordHash VARCHAR(100) NOT NULL)");

            Db.Run("IF NOT EXISTS (SELECT 1 FROM Users) " +
                   "INSERT INTO Users (UserName, PasswordSalt, PasswordHash) VALUES ('haris naeem', 'OtsfVqIJIoYzx2NwMamLOw==', '2aCNuKO8u6QZvEt67Sxb1RGnFLIYmE9awEr0iZMXQgs=')");

            // columns for "Forgot password" (the secret word is hashed too)
            Db.Run("IF COL_LENGTH('Users', 'AnswerHash') IS NULL " +
                   "ALTER TABLE Users ADD AnswerSalt VARCHAR(50) NULL, AnswerHash VARCHAR(100) NULL");

            Db.Run("UPDATE Users SET AnswerSalt = 'Rj68T7FsWZYtaxWTH6QTPA==', AnswerHash = 'DJ+UpQH7WwSGOCqwdMwVXFG3tk2cYbjXiKs8uZ4l6/w=' " +
                   "WHERE UserName = 'haris naeem' AND AnswerHash IS NULL");
        }
    }
}
