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
    public partial class AddTransactionForm : Form
    {
        private readonly TransactionRepository _transactionRepo = new TransactionRepository();
        public AddTransactionForm()
        {
            InitializeComponent();

            InitializeAddingOptions();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (nudAmount.Value <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir miktar girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var transaction = new Transaction
            {
                UserId = Session.CurrentUser!.Id,
                Type = cmbType.SelectedIndex == 0 ? TransactionType.Expense : TransactionType.Income,
                Amount = nudAmount.Value,
                Category = cmbCategory.SelectedItem!.ToString()!,
                Date = dtpDate.Value,
                Description = txtDescription.Text.Trim()
            };

            _transactionRepo.Add(transaction);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void InitializeAddingOptions()
        {
            cmbType.Items.Clear();
            cmbType.Items.AddRange(new[] { "Gider", "Gelir" });
            cmbType.SelectedIndex = 0;

            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new[] { "Gıda", "Ulaşım", "Fatura", "Eğlence", "Sağlık", "Maaş", "Diğer" });
            cmbCategory.SelectedIndex = 0;

            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.CustomFormat = "dd.MM.yyyy";
            dtpDate.Value = DateTime.Now;
        }
    }
}
