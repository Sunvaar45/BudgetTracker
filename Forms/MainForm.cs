using BudgetTracker.Data;
using BudgetTracker.Helpers;
using BudgetTracker.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BudgetTracker.Forms
{
    public partial class MainForm : Form
    {
        private readonly TransactionRepository _transactionRepo = new TransactionRepository();

        public MainForm()
        {
            InitializeComponent();

            LoadTransactions();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.CurrentUser = null;
            this.Close();
        }

        private void btnAddTransaction_Click(object sender, EventArgs e)
        {
            var addTransactionForm = new AddTransactionForm();
            addTransactionForm.ShowDialog();
            LoadTransactions();
        }

        private void LoadTransactions()
        {
            dgvTransactions.Rows.Clear();
            dgvTransactions.Columns.Clear();

            var transactions = _transactionRepo.GetTransactions(Session.CurrentUser!.Id);

            dgvTransactions.Columns.Add("Type", "Tür");
            dgvTransactions.Columns.Add("Amount", "Tutar");
            dgvTransactions.Columns.Add("Category", "Kategori");
            dgvTransactions.Columns.Add("Date", "Tarih");
            dgvTransactions.Columns.Add("Description", "Açıklama");

            int i = 0;
            int j = transactions.Count - 1;
            while (i <= j)
            {
                var transaction = transactions[i];
                string type = "";
                if (transaction.Type == TransactionType.Expense) 
                {
                    type = "Gider";
                }
                else if (transaction.Type == TransactionType.Income) 
                {
                    type = "Gelir";
                }
                else if (transaction.Type == TransactionType.ShoppingCartItem) 
                {
                    type = "Sepet Eşyası";
                }
                dgvTransactions.Rows.Add(type, transaction.Amount, transaction.Category, transaction.Date.ToString("dd.MM.yyyy"), transaction.Description);
                i++;
            }
        }
    }
}
