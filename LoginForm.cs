using System;
using System.Windows.Forms;

namespace AuthApp
{
    public partial class LoginForm : Form
    {
        private DatabaseHelper dbHelper = new DatabaseHelper();
        private bool captchaPassed = false;

        public LoginForm()
        {
            InitializeComponent();
            if (!dbHelper.TestConnection())
            {
                MessageBox.Show("Не удалось подключиться к базе данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!captchaPassed)
            {
                CaptchaForm captchaForm = new CaptchaForm();
                if (captchaForm.ShowDialog() == DialogResult.OK)
                    captchaPassed = true;
                else
                {
                    MessageBox.Show("Необходимо пройти капчу!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var userRow = dbHelper.GetUserByLogin(login);
            if (userRow == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Convert.ToBoolean(userRow["is_blocked"]))
            {
                MessageBox.Show("Ваш аккаунт заблокирован. Обратитесь к администратору.", "Доступ запрещен", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (userRow["password"].ToString() == password)
            {
                dbHelper.ResetFailedAttemptsAndUnblock(login);
                string role = userRow["role"].ToString();
                if (role == "admin")
                {
                    AdminForm adminForm = new AdminForm();
                    adminForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Добро пожаловать, " + login + "!", "Клиент", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                }
            }
            else
            {
                dbHelper.IncrementFailedAttempts(login);
                MessageBox.Show("Неверный пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                var updatedRow = dbHelper.GetUserByLogin(login);
                if (updatedRow != null && Convert.ToBoolean(updatedRow["is_blocked"]))
                    MessageBox.Show("Из-за превышения числа неудачных попыток ваш аккаунт заблокирован.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}