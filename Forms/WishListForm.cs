using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BudgetTracker.Data;
using BudgetTracker.Helpers;
using BudgetTracker.Models;

namespace BudgetTracker.Forms
{
    public partial class WishListForm : Form
    {
        private readonly TransactionRepository _transactionRepo = new TransactionRepository();
        private List<Transaction> _wishItems = new List<Transaction>();

        public WishListForm()
        {
            InitializeComponent();
            LoadWishList();
        }

        private void LoadWishList()
        {
            dgvWishList.Rows.Clear();
            dgvWishList.Columns.Clear();
            dgvWishList.Columns.Add("Id", "ID");
            dgvWishList.Columns["Id"].Visible = false;
            dgvWishList.Columns.Add("Amount", "Tutar");
            dgvWishList.Columns.Add("Category", "Kategori");
            dgvWishList.Columns.Add("Date", "Tarih");
            dgvWishList.Columns.Add("Description", "Açıklama");

            var allTransactions = _transactionRepo.GetTransactions(Session.CurrentUser!.Id);
            _wishItems = allTransactions.Where(t => (int)t.Type == 2).ToList();

            foreach (var item in _wishItems)
            {
                dgvWishList.Rows.Add(
                    item.Id,
                    item.Amount,
                    item.Category,
                    item.Date.ToString("dd.MM.yyyy"),
                    item.Description
                );
            }
        }

        private Transaction? GetSelectedWish()
        {
            if (dgvWishList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir istek seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            int selectedId = Convert.ToInt32(dgvWishList.SelectedRows[0].Cells["Id"].Value);
            return _wishItems.FirstOrDefault(x => x.Id == selectedId);
        }

        // AddTransaction formla istek ekleme kısmı
        private void btnAddWish_Click(object sender, EventArgs e)
        {
            using var addForm = new AddTransactionForm(isWishListMode: true);
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadWishList();
            }
        }

        // AddTransaction'la değerlerle güncelleme kısmı
        private void btnUpdateWish_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedWish();
            if (selected == null) return;

            using var editForm = new AddTransactionForm(selected);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadWishList();
            }
        }

        // gider olarak aktarma kısmsı
        private void btnConvertToExpense_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedWish();
            if (selected == null) return;

            selected.Type = TransactionType.Expense;
            selected.Date = DateTime.Now;
            _transactionRepo.Update(selected);

            MessageBox.Show("İstek satın alındı olarak işaretlendi ve giderlerinize aktarıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadWishList();
        }

        // silme kısmı
        private void btnDeleteWish_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedWish();
            if (selected == null) return;

            var confirm = MessageBox.Show("Seçili isteği listeden silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _transactionRepo.Delete(selected.Id, Session.CurrentUser!.Id);
                LoadWishList();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }


    }
}