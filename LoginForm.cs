using System;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
using Npgsql;

namespace pgSQL
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            passwordTextBox.UseSystemPasswordChar = true;
            this.AcceptButton = signInButton;

            //loginTextBox.Text = "kum";
            //passwordTextBox.Text = "123";
        }

        private void loginTextBox_Leave(object sender, EventArgs e)
        {
            string login = loginTextBox.Text.Trim();

            if (string.IsNullOrEmpty(login))
                return;

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT ""LastName"", ""FirstName"", ""MiddleName"", ""Photo"" 
                             FROM ""Users"" 
                             WHERE ""Login"" = @login";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lastNameTextBox.Text = reader.GetString(0); // Фамилия
                                firstNameTextBox.Text = reader.GetString(1); // Имя
                                middleNameTextBox.Text = reader.IsDBNull(2) ? "" : reader.GetString(2); // Отчество

                                if (!reader.IsDBNull(3))
                                {
                                    byte[] photoBytes = (byte[])reader[3];
                                    using (var ms = new MemoryStream(photoBytes))
                                    {
                                        pictureBox.Image = Image.FromStream(ms);
                                    }
                                }
                                else
                                {
                                    pictureBox.Image = null;
                                }
                            }
                            else
                            {
                                ClearUserInfo();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске пользователя: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                ClearUserInfo();
            }
        }

        private void ClearUserInfo()
        {
            lastNameTextBox.Text = string.Empty;
            firstNameTextBox.Text = string.Empty;
            middleNameTextBox.Text = string.Empty;
            pictureBox.Image = null;
        }

        private void signInButton_Click(object sender, EventArgs e)
        {
            string login = loginTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT ""UserID"", ""Password"", ""FirstName"", ""MiddleName"", ""LastName"", ""RoleID"" 
                             FROM ""Users"" 
                             WHERE ""Login"" = @login";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userId = reader.GetInt32(0);
                                string storedHashedPassword = reader.GetString(1);
                                string firstName = reader.GetString(2);
                                string middleName = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                string lastName = reader.GetString(4);
                                int roleId = reader.GetInt32(5);

                                if (AddUserForm.VerifyPassword(password, storedHashedPassword))
                                {
                                    // Сохраняем данные пользователя
                                    UserSession.CurrentUser = new UserInfo
                                    {
                                        UserId = userId,
                                        Login = login,
                                        FirstName = firstName,
                                        LastName = lastName,
                                        MiddleName = middleName,
                                        RoleId = roleId
                                    };

                                    this.Hide();
                                    MainForm mainForm = new MainForm();
                                    mainForm.Show();
                                }
                                else
                                {
                                    MessageBox.Show("Неверный логин или пароль!", "Ошибка входа",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Пользователь не найден!", "Ошибка входа",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }

    // Класс для хранения информации о пользователе
    public class UserInfo
    {
        public int UserId { get; set; }
        public string Login { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public int RoleId { get; set; }
    }

    // Класс для хранения данных сессии пользователя
    public static class UserSession
    {
        public static UserInfo? CurrentUser { get; set; }
    }
}