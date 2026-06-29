using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Data.SqlClient;

namespace AuthApp
{
    public class DatabaseHelper
    {
        private string connectionString = "Server=localhost;Database=UserAuthDB;Uid=root;Pwd=root;";

        public bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch { return false; }
        }

        public DataRow GetUserByLogin(string login)
        {
            string query = "SELECT id, login, password, role, is_blocked, failed_attempts FROM Users WHERE login = @login";
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@login", login);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        public void IncrementFailedAttempts(string login)
        {
            string query = "UPDATE Users SET failed_attempts = failed_attempts + 1 WHERE login = @login";
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            // Блокировка при 3+ попытках
            string select = "SELECT failed_attempts FROM Users WHERE login = @login";
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand(select, conn);
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                int attempts = Convert.ToInt32(cmd.ExecuteScalar());
                if (attempts >= 3)
                {
                    string update = "UPDATE Users SET is_blocked = TRUE WHERE login = @login";
                    MySqlCommand cmd2 = new MySqlCommand(update, conn);
                    cmd2.Parameters.AddWithValue("@login", login);
                    cmd2.ExecuteNonQuery();
                }
            }
        }

        public void ResetFailedAttemptsAndUnblock(string login)
        {
            string query = "UPDATE Users SET failed_attempts = 0, is_blocked = FALSE WHERE login = @login";
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetAllUsers()
        {
            string query = "SELECT id, login, role, is_blocked, failed_attempts FROM Users ORDER BY id";
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public bool AddUser(string login, string password, string role)
        {
            try
            {
                string query = "INSERT INTO Users (login, password, role) VALUES (@login, @password, @role)";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@role", role);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062) // Duplicate entry
            {
                return false;
            }
        }

        public bool UpdateUser(int id, string login, string password, string role, bool isBlocked)
        {
            try
            {
                string query = "UPDATE Users SET login = @login, password = @password, role = @role, is_blocked = @isBlocked WHERE id = @id";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.Parameters.AddWithValue("@isBlocked", isBlocked);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public bool DeleteUser(int id)
        {
            try
            {
                string query = "DELETE FROM Users WHERE id = @id";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public bool UnblockUser(int id)
        {
            try
            {
                string query = "UPDATE Users SET is_blocked = FALSE, failed_attempts = 0 WHERE id = @id";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}