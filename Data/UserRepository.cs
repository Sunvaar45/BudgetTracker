using BudgetTracker.Helpers;
using BudgetTracker.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace BudgetTracker.Data
{
    public class UserRepository
    {
        public bool RegisterUser(string username, string password)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            // check if the username already exists
            string checkSql = "SELECT COUNT(*) FROM Users WHERE Username = @u";
            using var checkCmd = new SqliteCommand(checkSql, conn);
            checkCmd.Parameters.AddWithValue("@u", username);
            int userCount = Convert.ToInt32(checkCmd.ExecuteScalar());
            if (userCount > 0)
            {
                return false;
            }

            // insert the new user into the users table
            string sql = "INSERT INTO Users (Username, PasswordHash) VALUES (@u, @p)";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", PasswordHelper.HashPassword(password));
            cmd.ExecuteNonQuery();
            return true;
        }

        public User? LoginUser(string username, string password)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = "SELECT Id, Username FROM Users WHERE Username = @u AND PasswordHash = @p";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", PasswordHelper.HashPassword(password));

            using var reader = cmd.ExecuteReader();
            if (reader.Read()) // Check if a record was found
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1)
                };
            }

            return null;
        }
    }
}
