using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetTracker.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public TransactionType Type { get; set; }
        public string TypeText => Type switch
        {
            TransactionType.Expense => "Gider",
            TransactionType.Income => "Gelir",
            TransactionType.ShoppingCartItem => "Alışveriş Sepeti Öğesi",
            _ => "Bilinmeyen"
        };
        public decimal Amount { get; set; }
        public string Category { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public enum TransactionType
    {
        Expense = 0, // Gider
        Income = 1, // Gelir
        ShoppingCartItem = 2
    }
}
