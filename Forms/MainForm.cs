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

            InitializeFilterControls();
            FilterAndListTransactions();
        }

        private void btnAddTransaction_Click(object sender, EventArgs e)
        {
            var addTransactionForm = new AddTransactionForm();
            addTransactionForm.ShowDialog();
            FilterAndListTransactions();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            FilterAndListTransactions();
        }

        private void FilterAndListTransactions()
        {
            if (dtpFilterStartDate.Value.Date > dtpFilterEndDate.Value.Date)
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

        private void LoadTransactions(DateTime? startDate = null, DateTime? endDate = null, string? category = null)
        {
            dgvTransactions.Rows.Clear();
            dgvTransactions.Columns.Clear();

            dgvTransactions.Columns.Add("Type", "Tür");
            dgvTransactions.Columns.Add("Amount", "Tutar");
            dgvTransactions.Columns.Add("Category", "Kategori");
            dgvTransactions.Columns.Add("Date", "Tarih");
            dgvTransactions.Columns.Add("Description", "Açıklama");

            decimal expenseAmount = 0;
            decimal incomeAmount = 0;

            var transactions = _transactionRepo.GetTransactions(Session.CurrentUser!.Id, startDate, endDate, category);
            foreach (var transaction in transactions)
            {
                if ((int)transaction.Type == 2)
                    continue;
                string type = "";
                if (transaction.Type == TransactionType.Expense)
                {
                    type = "Gider";
                    expenseAmount += transaction.Amount;
                }
                else if (transaction.Type == TransactionType.Income)
                {
                    type = "Gelir";
                    incomeAmount += transaction.Amount;
                }

                dgvTransactions.Rows.Add(
                    type,
                    transaction.Amount,
                    transaction.Category,
                    transaction.Date.ToString("dd.MM.yyyy"),
                    transaction.Description
                );
            }
            decimal netAmount = incomeAmount - expenseAmount;

            lblIncome.Text = incomeAmount.ToString();
            lblExpense.Text = expenseAmount.ToString();

            if (netAmount < 0)
            {
                lblNetStatus.ForeColor = Color.Red;
            }
            else if (netAmount > 0)
            {
                lblNetStatus.ForeColor = Color.Green;
            }
            else
            {
                lblNetStatus.ForeColor = Color.Black;
            }
            lblNetStatus.Text = netAmount.ToString();
        }

        private void InitializeFilterControls()
        {
            cmbFilterCategory.Items.Clear();
            cmbFilterCategory.Items.AddRange(new[] { "Tümü", "Gıda", "Ulaşım", "Fatura", "Eğlence", "Sağlık", "Maaş", "Diğer" });
            cmbFilterCategory.SelectedIndex = 0;

            dtpFilterStartDate.Format = DateTimePickerFormat.Custom;
            dtpFilterStartDate.CustomFormat = "dd.MM.yyyy";
            dtpFilterStartDate.Value = DateTime.Today.AddMonths(-1);

            dtpFilterEndDate.Format = DateTimePickerFormat.Custom;
            dtpFilterEndDate.CustomFormat = "dd.MM.yyyy";
            dtpFilterEndDate.Value = DateTime.Now;
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            InitializeFilterControls();
            FilterAndListTransactions();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.CurrentUser = null;
            this.Close();
        }

        private void btnWishList_Click(object sender, EventArgs e)
        {
            using var wishListForm = new WishListForm();
            wishListForm.ShowDialog();
            FilterAndListTransactions();
        }
    }
}
