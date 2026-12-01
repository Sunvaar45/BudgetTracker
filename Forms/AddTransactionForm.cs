using BudgetTracker.Data;
using BudgetTracker.Helpers;
using BudgetTracker.Models;
using System;
using System.Windows.Forms;

namespace BudgetTracker.Forms
{
    public partial class AddTransactionForm : Form
    {
        private readonly TransactionRepository _transactionRepo = new TransactionRepository();
        private readonly Transaction? _editingTransaction;
        private readonly bool _isWishListMode;

        public AddTransactionForm(bool isWishListMode = false)  // gelir-gider ve istek listesi ekleme
        {
            InitializeComponent();
            _isWishListMode = isWishListMode;
            InitializeAddingOptions();
        }

        public AddTransactionForm(Transaction existingTransaction)  // güncelleme
        {
            InitializeComponent();
            _editingTransaction = existingTransaction;
            _isWishListMode = (int)existingTransaction.Type == 2;
            InitializeAddingOptions();
            FillExistingData();
        }

        private void InitializeAddingOptions()
        {
            cmbType.Items.Clear();

            if (_isWishListMode)
            {
                // istek ekleme modundaysa kilitler istek yazılı kalır
                cmbType.Items.Add("İstek");
                cmbType.SelectedIndex = 0;
                cmbType.Enabled = false;
                this.Text = _editingTransaction == null ? "Yeni İstek Ekle" : "İsteği Güncelle";
            }
            else
            {
                // normal versiyon gelir-gider ekleme modu yani
                cmbType.Items.AddRange(new[] { "Gider", "Gelir" });
                cmbType.SelectedIndex = 0;
                cmbType.Enabled = true;
            }

            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new[] { "Gıda", "Ulaşım", "Fatura", "Eğlence", "Sağlık", "Maaş", "Diğer" });
            cmbCategory.SelectedIndex = 0;

            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.CustomFormat = "dd.MM.yyyy";
            dtpDate.Value = DateTime.Now;
        }

        private void FillExistingData()
        {
            if (_editingTransaction == null) return;

            nudAmount.Value = _editingTransaction.Amount;
            cmbCategory.SelectedItem = _editingTransaction.Category;
            dtpDate.Value = _editingTransaction.Date;
            txtDescription.Text = _editingTransaction.Description;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (nudAmount.Value <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir miktar girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // istek modunu belirleme kısmı
            TransactionType selectedType;
            if (_isWishListMode == true)
            {
                selectedType = (TransactionType)2;}
            else if (cmbType.SelectedIndex == 0)
            {
                selectedType = TransactionType.Expense;}
            else
            {
                selectedType = TransactionType.Income;}


            if (_editingTransaction == null)
            {
                // yeni kayıt
                var transaction = new Transaction
                {
                    UserId = Session.CurrentUser!.Id,
                    Type = selectedType,
                    Amount = nudAmount.Value,
                    Category = cmbCategory.SelectedItem!.ToString()!,
                    Date = dtpDate.Value,
                    Description = txtDescription.Text.Trim()
                };
                _transactionRepo.Add(transaction);
            }
            else
            {
                // istek güncellemesi
                _editingTransaction.Amount = nudAmount.Value;
                _editingTransaction.Category = cmbCategory.SelectedItem!.ToString()!;
                _editingTransaction.Date = dtpDate.Value;
                _editingTransaction.Description = txtDescription.Text.Trim();
                _transactionRepo.Update(_editingTransaction);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}