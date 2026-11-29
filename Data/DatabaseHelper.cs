using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetTracker.Data
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString = "Data Source=budget_tracker.db";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }

        public static void InitializeDatabase()
        {
            using var conn = GetConnection();
            conn.Open();

            string createUsersTable = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL
                );";

            string createTransactionsTable = @"
                CREATE TABLE IF NOT EXISTS Transactions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    Type INTEGER NOT NULL, -- 0: Expense, 1: Income, 2: ShoppingCartItem
                    Amount REAL NOT NULL,
                    Category TEXT NOT NULL,
                    Date TEXT NOT NULL, -- yyyy-MM-dd format
                    Description TEXT,
                    FOREIGN KEY(UserId) REFERENCES Users(Id)
                );";

            using var cmd = new SqliteCommand(createUsersTable, conn);
            cmd.ExecuteNonQuery();

            using var cmd2 = new SqliteCommand(createTransactionsTable, conn);
            cmd2.ExecuteNonQuery();
        }
    }
}
