using System;
using System.Data;
using System.Windows.Forms;

namespace AuthApp
{
    public partial class AdminForm : Form
    {
        private DatabaseHelper dbHelper = new DatabaseHelper();

        public AdminForm()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            DataTable dt = dbHelper.GetAllUsers();
            dataGridViewUsers.DataSource = dt;
            if (dataGridViewUsers.Columns.Count > 0)
            {
                dataGridViewUsers.Columns["id"].HeaderText = "ID";
                dataGridViewUsers.Columns["login"].HeaderText = "Логин";
                dataGridViewUsers.Columns["role"].HeaderText = "Роль";
                dataGridViewUsers.Columns["is_blocked"].HeaderText = "Заблокирован";
                dataGridViewUsers.Columns["failed_attempts"].HeaderText = "Попытки";
            }
            ClearFields();
        }

        private void ClearFields()
        {
            txtLogin.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
            chkBlocked.Checked = false;
        }

        private void dataGridViewUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewUsers.CurrentRow != null)
            {
                DataRowView row = dataGridViewUsers.CurrentRow.DataBoundItem as DataRowView;
                if (row != null)
                {
                    txtLogin.Text = row["login"].ToString();
                    string login = row["login"].ToString();
                    var userRow = dbHelper.GetUserByLogin(login);
                    txtPassword.Text = userRow?["password"]?.ToString() ?? "";
                    cmbRole.Text = row["role"].ToString();
                    chkBlocked.Checked = Convert.ToBoolean(row["is_blocked"]);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cmbRole.Text.Trim();
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dbHelper.AddUser(login, password, role))
            {
                MessageBox.Show("Пользователь добавлен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            else
                MessageBox.Show("Пользователь с таким логином уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя для изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(dataGridViewUsers.CurrentRow.Cells["id"].Value);
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cmbRole.Text.Trim();
            bool isBlocked = chkBlocked.Checked;
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dbHelper.UpdateUser(id, login, password, role, isBlocked))
            {
                MessageBox.Show("Пользователь обновлен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            else
                MessageBox.Show("Ошибка обновления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(dataGridViewUsers.CurrentRow.Cells["id"].Value);
            if (MessageBox.Show("Удалить выбранного пользователя?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (dbHelper.DeleteUser(id))
                {
                    MessageBox.Show("Пользователь удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                }
                else
                    MessageBox.Show("Ошибка удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUnblock_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя для разблокировки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(dataGridViewUsers.CurrentRow.Cells["id"].Value);
            if (dbHelper.UnblockUser(id))
            {
                MessageBox.Show("Пользователь разблокирован.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            else
                MessageBox.Show("Ошибка разблокировки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadUsers();

        private void AdminForm_FormClosed(object sender, FormClosedEventArgs e) => Application.Exit();
    }
}