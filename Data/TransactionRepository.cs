using BudgetTracker.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetTracker.Data
{
    public class TransactionRepository
    {
        public void Add(Transaction transaction)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = @"INSERT INTO Transactions (UserId, Type, Amount, Category, Date, Description) 
                            VALUES (@userId, @type, @amount, @category, @date, @description)";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userId", transaction.UserId);
            cmd.Parameters.AddWithValue("@type", (int)transaction.Type);
            cmd.Parameters.AddWithValue("@amount", transaction.Amount);
            cmd.Parameters.AddWithValue("@category", transaction.Category);
            cmd.Parameters.AddWithValue("@date", transaction.Date.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@description", transaction.Description ?? string.Empty);
            cmd.ExecuteNonQuery();
        }

        public List<Transaction> GetTransactions(
            int userId,
            DateTime? startDate = null,
            DateTime? endDate = null,
            string? category = null)
        {
            var list = new List<Transaction>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = @"SELECT Id, UserId, Type, Amount, Category, Date, Description 
                            FROM Transactions WHERE UserId = @userId";
            if (startDate.HasValue)
            {
                sql += " AND Date >= @startDate";
            }
            if (endDate.HasValue)
            {
                sql += " AND Date <= @endDate";
            }
            if (!string.IsNullOrEmpty(category))
            {
                sql += " AND Category = @category";
            }
            sql += " ORDER BY Date DESC, Id DESC";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            if (startDate.HasValue)
            {
                cmd.Parameters.AddWithValue("@startDate", startDate.Value.ToString("yyyy-MM-dd"));
            }
            if (endDate.HasValue)
            {
                cmd.Parameters.AddWithValue("@endDate", endDate.Value.ToString("yyyy-MM-dd"));
            }
            if (!string.IsNullOrEmpty(category))
            {
                cmd.Parameters.AddWithValue("@category", category);
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Transaction
                {
                    Id = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    Type = (TransactionType)reader.GetInt32(2),
                    Amount = reader.GetDecimal(3),
                    Category = reader.GetString(4),
                    Date = DateTime.Parse(reader.GetString(5)),
                    Description = reader.IsDBNull(6) ? string.Empty : reader.GetString(6)
                });
            }

            return list;
        }


        //-----------------------
        public void Update(Transaction transaction) //istek listesi için güncelleme yapma
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = @"UPDATE Transactions 
                   SET Type = @type, 
                       Amount = @amount, 
                       Category = @category, 
                       Date = @date, 
                       Description = @description 
                   WHERE Id = @id AND UserId = @userId";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@type", (int)transaction.Type);
            cmd.Parameters.AddWithValue("@amount", transaction.Amount);
            cmd.Parameters.AddWithValue("@category", transaction.Category);
            cmd.Parameters.AddWithValue("@date", transaction.Date.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@description", transaction.Description ?? string.Empty);
            cmd.Parameters.AddWithValue("@id", transaction.Id);
            cmd.Parameters.AddWithValue("@userId", transaction.UserId);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id, int userId) //istek listesi için silme
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = "DELETE FROM Transactions WHERE Id = @id AND UserId = @userId";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.ExecuteNonQuery();
        }
    }
    

}
