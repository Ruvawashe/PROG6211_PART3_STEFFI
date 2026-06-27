using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace CybersecurityChatbotGUI
{
    // ── MySQL database manager for cybersecurity tasks ────────────────────────
    public class DatabaseManager
    {
        // Update pwd= with your MySQL root password
        private const string ConnectionString =
            "server=localhost;database=CyberChatbotDB;uid=root;pwd=yourpassword;";

        // ── Create database and table if they don't exist ─────────────────────
        public static void Initialise()
        {
            // First connect without a specific database to create it if needed
            string noDb = "server=localhost;uid=root;pwd=yourpassword;";
            using var con = new MySqlConnection(noDb);
            con.Open();

            string createDb = "CREATE DATABASE IF NOT EXISTS CyberChatbotDB;";
            new MySqlCommand(createDb, con).ExecuteNonQuery();

            string useDb = "USE CyberChatbotDB;";
            new MySqlCommand(useDb, con).ExecuteNonQuery();

            string createTable = @"
                CREATE TABLE IF NOT EXISTS Tasks (
                    Id          INT AUTO_INCREMENT PRIMARY KEY,
                    Title       VARCHAR(200) NOT NULL,
                    Description VARCHAR(500),
                    Reminder    VARCHAR(100),
                    IsCompleted TINYINT(1) DEFAULT 0,
                    CreatedAt   DATETIME   DEFAULT CURRENT_TIMESTAMP
                );";
            new MySqlCommand(createTable, con).ExecuteNonQuery();
        }

        // ── Add a new task ─────────────────────────────────────────────────────
        public static int AddTask(string title, string description, string reminder)
        {
            using var con = new MySqlConnection(ConnectionString);
            con.Open();
            string sql = "INSERT INTO Tasks (Title, Description, Reminder) VALUES (@t, @d, @r);";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@t", title);
            cmd.Parameters.AddWithValue("@d", description);
            cmd.Parameters.AddWithValue("@r", reminder);
            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        // ── Get all tasks ──────────────────────────────────────────────────────
        public static List<CyberTask> GetAllTasks()
        {
            var list = new List<CyberTask>();
            using var con = new MySqlConnection(ConnectionString);
            con.Open();
            string sql = "SELECT * FROM Tasks ORDER BY CreatedAt DESC;";
            using var cmd = new MySqlCommand(sql, con);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CyberTask
                {
                    Id          = reader.GetInt32("Id"),
                    Title       = reader.GetString("Title"),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? "" : reader.GetString("Description"),
                    Reminder    = reader.IsDBNull(reader.GetOrdinal("Reminder"))    ? "" : reader.GetString("Reminder"),
                    IsCompleted = reader.GetBoolean("IsCompleted"),
                    CreatedAt   = reader.GetDateTime("CreatedAt")
                });
            }
            return list;
        }

        // ── Mark a task as completed ───────────────────────────────────────────
        public static void CompleteTask(int id)
        {
            using var con = new MySqlConnection(ConnectionString);
            con.Open();
            string sql = "UPDATE Tasks SET IsCompleted = 1 WHERE Id = @id;";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ── Delete a task ──────────────────────────────────────────────────────
        public static void DeleteTask(int id)
        {
            using var con = new MySqlConnection(ConnectionString);
            con.Open();
            string sql = "DELETE FROM Tasks WHERE Id = @id;";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
