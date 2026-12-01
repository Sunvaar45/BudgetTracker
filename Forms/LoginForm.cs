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
    public partial class LoginForm : Form
    {
        private readonly UserRepository _userRepo = new UserRepository();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // either fail or set the session and hide login form
            var user = _userRepo.LoginUser(username, password);
            if (user == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Giriş başarılı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Session.CurrentUser = user;
            this.Hide();

            // show main form after login
            using var mainForm = new MainForm();
            mainForm.ShowDialog();
            if (Session.CurrentUser == null)
            {
                txtPassword.Clear();
                this.Show();
                return;
            }
            this.Close();
        }

        private void btnGoToRegister_Click(object sender, EventArgs e)
        {
            Hide();

            using (var registerForm = new RegisterForm())
            {
                registerForm.ShowDialog();
            }

            Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
