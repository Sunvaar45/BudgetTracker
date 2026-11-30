namespace BudgetTracker.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnLogout = new Button();
            dgvTransactions = new DataGridView();
            btnAddTransaction = new Button();
            cmbFilterCategory = new ComboBox();
            dtpFilterStartDate = new DateTimePicker();
            dtpFilterEndDate = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnFilter = new Button();
            btnClearFilter = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
            SuspendLayout();
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(917, 567);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(86, 36);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Çıkış Yap";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // dgvTransactions
            // 
            dgvTransactions.AllowUserToAddRows = false;
            dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransactions.Location = new Point(12, 12);
            dgvTransactions.Name = "dgvTransactions";
            dgvTransactions.ReadOnly = true;
            dgvTransactions.Size = new Size(704, 591);
            dgvTransactions.TabIndex = 1;
            // 
            // btnAddTransaction
            // 
            btnAddTransaction.Location = new Point(732, 38);
            btnAddTransaction.Name = "btnAddTransaction";
            btnAddTransaction.Size = new Size(131, 38);
            btnAddTransaction.TabIndex = 2;
            btnAddTransaction.Text = "Gelir / Gider Ekle";
            btnAddTransaction.UseVisualStyleBackColor = true;
            btnAddTransaction.Click += btnAddTransaction_Click;
            // 
            // cmbFilterCategory
            // 
            cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterCategory.FormattingEnabled = true;
            cmbFilterCategory.Location = new Point(732, 131);
            cmbFilterCategory.Name = "cmbFilterCategory";
            cmbFilterCategory.Size = new Size(121, 23);
            cmbFilterCategory.TabIndex = 3;
            // 
            // dtpFilterStartDate
            // 
            dtpFilterStartDate.Format = DateTimePickerFormat.Short;
            dtpFilterStartDate.Location = new Point(732, 160);
            dtpFilterStartDate.Name = "dtpFilterStartDate";
            dtpFilterStartDate.Size = new Size(121, 23);
            dtpFilterStartDate.TabIndex = 4;
            // 
            // dtpFilterEndDate
            // 
            dtpFilterEndDate.Format = DateTimePickerFormat.Short;
            dtpFilterEndDate.Location = new Point(732, 189);
            dtpFilterEndDate.Name = "dtpFilterEndDate";
            dtpFilterEndDate.Size = new Size(121, 23);
            dtpFilterEndDate.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(859, 134);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 6;
            label1.Text = "Kategori";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(859, 166);
            label2.Name = "label2";
            label2.Size = new Size(48, 15);
            label2.TabIndex = 7;
            label2.Text = "İlk Tarih";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(859, 195);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 8;
            label3.Text = "Son Tarih";
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(732, 218);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(75, 23);
            btnFilter.TabIndex = 9;
            btnFilter.Text = "Filtrele";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnClearFilter
            // 
            btnClearFilter.Location = new Point(813, 218);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(75, 23);
            btnClearFilter.TabIndex = 10;
            btnClearFilter.Text = "Temizle";
            btnClearFilter.UseVisualStyleBackColor = true;
            btnClearFilter.Click += btnClearFilter_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1015, 615);
            Controls.Add(btnClearFilter);
            Controls.Add(btnFilter);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtpFilterEndDate);
            Controls.Add(dtpFilterStartDate);
            Controls.Add(cmbFilterCategory);
            Controls.Add(btnAddTransaction);
            Controls.Add(dgvTransactions);
            Controls.Add(btnLogout);
            Name = "MainForm";
            Text = "Ana Sayfa";
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogout;
        private DataGridView dgvTransactions;
        private Button btnAddTransaction;
        private ComboBox cmbFilterCategory;
        private DateTimePicker dtpFilterStartDate;
        private DateTimePicker dtpFilterEndDate;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnFilter;
        private Button btnClearFilter;
    }
}