using BudgetTracker.Data;
using BudgetTracker.Helpers;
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
            var transactions = _transactionRepo.GetTransactions(Session.CurrentUser!.Id);
            dgvTransactions.DataSource = transactions;

            // hide unnecessary columns
            if (dgvTransactions.Columns["Id"] != null) {
                dgvTransactions.Columns["Id"].Visible = false;
            }
            if (dgvTransactions.Columns["UserId"] != null) {
                dgvTransactions.Columns["UserId"].Visible = false;
            }
            if (dgvTransactions.Columns["Type"] != null) {
                dgvTransactions.Columns["Type"].Visible = false;
            }

            // translate column headers
            if (dgvTransactions.Columns["TypeText"] != null) {                 
                dgvTransactions.Columns["TypeText"].HeaderText = "Tür";
            }
            if (dgvTransactions.Columns["Amount"] != null) {
                dgvTransactions.Columns["Amount"].HeaderText = "Tutar";
            }
            if (dgvTransactions.Columns["Category"] != null) {
                dgvTransactions.Columns["Category"].HeaderText = "Kategori";
            }
            if (dgvTransactions.Columns["Date"] != null) {
                dgvTransactions.Columns["Date"].HeaderText = "Tarih";
            }
            if (dgvTransactions.Columns["Description"] != null) {
                dgvTransactions.Columns["Description"].HeaderText = "Açıklama";
            }
        }
    }
}
