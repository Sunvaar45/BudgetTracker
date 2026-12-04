namespace BudgetTracker.Forms
{
    partial class WishListForm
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
            btnAdd = new Button();
            btnUpdateWish = new Button();
            btnConvertToExpense = new Button();
            btnDeleteWish = new Button();
            dgvWishList = new DataGridView();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvWishList).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(530, 37);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(92, 47);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Ekle";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAddWish_Click;
            // 
            // btnUpdateWish
            // 
            btnUpdateWish.Location = new Point(530, 90);
            btnUpdateWish.Name = "btnUpdateWish";
            btnUpdateWish.Size = new Size(92, 47);
            btnUpdateWish.TabIndex = 1;
            btnUpdateWish.Text = "Güncelle";
            btnUpdateWish.UseVisualStyleBackColor = true;
            btnUpdateWish.Click += btnUpdateWish_Click;
            // 
            // btnConvertToExpense
            // 
            btnConvertToExpense.Location = new Point(530, 143);
            btnConvertToExpense.Name = "btnConvertToExpense";
            btnConvertToExpense.Size = new Size(92, 47);
            btnConvertToExpense.TabIndex = 2;
            btnConvertToExpense.Text = "Gidere Aktar";
            btnConvertToExpense.UseVisualStyleBackColor = true;
            btnConvertToExpense.Click += btnConvertToExpense_Click;
            // 
            // btnDeleteWish
            // 
            btnDeleteWish.Location = new Point(530, 196);
            btnDeleteWish.Name = "btnDeleteWish";
            btnDeleteWish.Size = new Size(92, 47);
            btnDeleteWish.TabIndex = 3;
            btnDeleteWish.Text = "Vazgeç / Sil";
            btnDeleteWish.UseVisualStyleBackColor = true;
            btnDeleteWish.Click += btnDeleteWish_Click;
            // 
            // dgvWishList
            // 
            dgvWishList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWishList.Location = new Point(55, 37);
            dgvWishList.MultiSelect = false;
            dgvWishList.Name = "dgvWishList";
            dgvWishList.ReadOnly = true;
            dgvWishList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWishList.Size = new Size(447, 206);
            dgvWishList.TabIndex = 4;
            // 
            // button1
            // 
            button1.Location = new Point(530, 296);
            button1.Name = "button1";
            button1.Size = new Size(92, 47);
            button1.TabIndex = 5;
            button1.Text = "Geri";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // WishListForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(648, 355);
            Controls.Add(button1);
            Controls.Add(dgvWishList);
            Controls.Add(btnDeleteWish);
            Controls.Add(btnConvertToExpense);
            Controls.Add(btnUpdateWish);
            Controls.Add(btnAdd);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "WishListForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "İstek Listesi";
            ((System.ComponentModel.ISupportInitialize)dgvWishList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnAdd;
        private Button btnUpdateWish;
        private Button btnConvertToExpense;
        private Button btnDeleteWish;
        private DataGridView dgvWishList;
        private Button button1;
    }
}