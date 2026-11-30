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
            InitializeFilterControls();
        }

        private void btnAddTransaction_Click(object sender, EventArgs e)
        {
            var addTransactionForm = new AddTransactionForm();
            addTransactionForm.ShowDialog();
            LoadTransactions();
        }

        private void LoadTransactions(DateTime? startDate = null, DateTime? endDate = null, string? category = null)
        {
            dgvTransactions.Rows.Clear();
            dgvTransactions.Columns.Clear();

            dgvTransactions.Columns.Add("Type", "Tür");
            dgvTransactions.Columns.Add("Amount", "Tutar");
            dgvTransactions.Columns.Add("Category", "Kategori");
            dgvTransactions.Columns.Add("Date", "Tarih");
            dgvTransactions.Columns.Add("Description", "Açıklama");

            var transactions = _transactionRepo.GetTransactions(Session.CurrentUser!.Id, startDate, endDate, category);
            foreach (var transaction in transactions)
            {
                string type = "";
                if (transaction.Type == TransactionType.Expense)
                {
                    type = "Gider";
                }
                else if (transaction.Type == TransactionType.Income)
                {
                    type = "Gelir";
                }

                dgvTransactions.Rows.Add(
                    type,
                    transaction.Amount,
                    transaction.Category,
                    transaction.Date.ToString("dd.MM.yyyy"),
                    transaction.Description
                );
            }
        }

        private void InitializeFilterControls()
        {
            cmbFilterCategory.Items.Clear();
            cmbFilterCategory.Items.AddRange(new[] { "Tümü", "Gıda", "Ulaşım", "Fatura", "Eğlence", "Sağlık", "Maaş", "Diğer" });
            cmbFilterCategory.SelectedIndex = 0;
            dtpFilterStartDate.Value = DateTime.Now.AddMonths(-1);
            dtpFilterEndDate.Value = DateTime.Now;
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (dtpFilterStartDate.Value > dtpFilterEndDate.Value)
            {
                MessageBox.Show("Başlangıç tarihi, bitiş tarihinden büyük olamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string? selectedCategory = null;
            if (cmbFilterCategory.SelectedIndex != 0)
            {
                selectedCategory = cmbFilterCategory.SelectedItem!.ToString();
            }

            LoadTransactions(dtpFilterStartDate.Value, dtpFilterEndDate.Value, selectedCategory);
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            InitializeFilterControls();
            LoadTransactions();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.CurrentUser = null;
            this.Close();
        }
    }
}
