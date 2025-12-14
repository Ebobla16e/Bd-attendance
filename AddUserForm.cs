using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace pgSQL
{
    public partial class AddUserForm : Form
    {
        byte[] photoBytes;

        public AddUserForm()
        {
            InitializeComponent();
        }



        private void addPhotoButton_Click(object sender, EventArgs e)
        {
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Image Files (*.bmp;*.jpg;*.jpeg;*.png)|*.bmp;*.jpg;*.jpeg;*.png",
                    Title = "Выберите фотографию сотрудника"
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Сохраняем изображение в массив байтов
                        using (FileStream fs = new FileStream(openFileDialog.FileName, FileMode.Open, FileAccess.Read))
                        {
                            photoBytes = new byte[fs.Length];
                            fs.Read(photoBytes, 0, (int)fs.Length);
                        }

                        // Отображаем изображение в PictureBox
                        pictureBox.Image = Image.FromFile(openFileDialog.FileName);

                        MessageBox.Show("Фотография успешно загружена", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при загрузке фотографии: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void AddUserForm_Load(object sender, EventArgs e)
        {
            LoadRolesToComboBox();
        }

        private void LoadRolesToComboBox()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                var cmd = new NpgsqlCommand(@"SELECT ""RoleID"", ""Name"" FROM ""Roles"" ORDER BY ""Name""", conn);
                var adapter = new NpgsqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                roleComboBox.DataSource = dt;
                roleComboBox.DisplayMember = "Name";
                roleComboBox.ValueMember = "RoleID";
            }
        }

        private void addRoleButton_Click(object sender, EventArgs e)
        {
            string newRoleName = roleComboBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(newRoleName))
            {
                MessageBox.Show("Введите название роли!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();

                // Проверка наличия роли (без учета регистра)
                string checkQuery = @"SELECT COUNT(*) FROM ""Roles"" WHERE LOWER(""Name"") = LOWER(@name)";
                using (var checkCmd = new NpgsqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@name", newRoleName);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Такая роль уже существует!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                // Добавление новой роли
                string insertQuery = @"INSERT INTO ""Roles"" (""Name"") VALUES (@name)";
                using (var insertCmd = new NpgsqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@name", newRoleName);
                    insertCmd.ExecuteNonQuery();
                }

                MessageBox.Show("Роль успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Обновляем выпадающий список ролей
                LoadRolesToComboBox();
            }
        }



        public static string HashPasswordWithSalt(string password)
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] salt = new byte[16]; // Размер соли — 16 байт
                rng.GetBytes(salt);

                // Используем PBKDF2 для хеширования пароля
                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000)) // 10000 итераций
                {
                    byte[] hash = pbkdf2.GetBytes(20); // Длина хеша 20 байт

                    // Соединяем соль и хеш в одну строку, разделяя их через двоеточие
                    byte[] hashBytes = new byte[salt.Length + hash.Length];
                    Array.Copy(salt, 0, hashBytes, 0, salt.Length);
                    Array.Copy(hash, 0, hashBytes, salt.Length, hash.Length);

                    return Convert.ToBase64String(hashBytes); // Сохраняем это в БД
                }
            }
        }

        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            byte[] hashBytes = Convert.FromBase64String(storedHash);

            // Извлекаем соль, которая хранится в первых 16 байтах
            byte[] salt = new byte[16];
            Array.Copy(hashBytes, 0, salt, 0, salt.Length);

            // Хешируем введённый пароль с этой же солью
            using (var pbkdf2 = new Rfc2898DeriveBytes(enteredPassword, salt, 10000))
            {
                byte[] enteredHash = pbkdf2.GetBytes(20);

                // Сравниваем хеши (без соли)
                for (int i = 0; i < 20; i++)
                {
                    if (enteredHash[i] != hashBytes[i + 16]) // Сравниваем только хешы
                    {
                        return false;
                    }
                }
            }

            return true;
        }




        private void registerButton_Click(object sender, EventArgs e)
        {
            // Проверка заполнения обязательных полей
            if (string.IsNullOrWhiteSpace(lastNameTextBox.Text) ||    // Фамилия
                string.IsNullOrWhiteSpace(firstNameTextBox.Text) ||    // Имя
                string.IsNullOrWhiteSpace(loginTextBox.Text) ||    // Логин
                string.IsNullOrWhiteSpace(passwordTextBox.Text) ||    // Пароль
                roleComboBox.SelectedValue == null)
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Хеширование пароля с солью
            string hashedPassword = HashPasswordWithSalt(passwordTextBox.Text);


            using (var conn = Database.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Добавление пользователя с хешированным паролем (с солью внутри)
                        string userQuery = @"
                    INSERT INTO ""Users"" (""Login"", ""Password"", ""LastName"", ""FirstName"", ""MiddleName"", ""Birthday"", ""Photo"", ""RoleID"")
                    VALUES (@login, @password, @lastName, @firstName, @middleName, @birthday, @photo, @roleId)
                    RETURNING ""UserID""";

                        using (var userCmd = new NpgsqlCommand(userQuery, conn, transaction))
                        {
                            userCmd.Parameters.AddWithValue("@login", loginTextBox.Text);
                            userCmd.Parameters.AddWithValue("@password", hashedPassword);
                            userCmd.Parameters.AddWithValue("@lastName", lastNameTextBox.Text);
                            userCmd.Parameters.AddWithValue("@firstName", firstNameTextBox.Text);
                            userCmd.Parameters.AddWithValue("@middleName", string.IsNullOrWhiteSpace(middleNameTextBox.Text) ? (object)DBNull.Value : middleNameTextBox.Text);
                            userCmd.Parameters.AddWithValue("@birthday", birthdayPicker.Value.Date);
                            userCmd.Parameters.AddWithValue("@roleId", (int)roleComboBox.SelectedValue);
                            userCmd.Parameters.AddWithValue("@photo", photoBytes ?? (object)DBNull.Value);

                            int newUserId = (int)userCmd.ExecuteScalar();

                            // Добавление привилегий
                            foreach (var item in privilegesCheckedListBox.CheckedItems)
                            {
                                string privilegeType = item.ToString().Trim(); // Получаем строку с привилегией

                                // Проверяем, существует ли такая привилегия в базе данных
                                string privilegeQuery = @"SELECT ""PrivilegeID"" FROM public.""Priveleges"" WHERE ""PrivilegeType"" = @privilegeType";

                                using (var privilegeCmd = new NpgsqlCommand(privilegeQuery, conn, transaction))
                                {
                                    privilegeCmd.Parameters.AddWithValue("@privilegeType", privilegeType);

                                    var privilegeId = privilegeCmd.ExecuteScalar(); // Получаем ID привилегии

                                    if (privilegeId != null)
                                    {
                                        // Вставляем привилегию для пользователя в таблицу Users_Priveleges
                                        string insertPrivilegeQuery = @"INSERT INTO public.""Users_Priveleges"" (""Users_UserID"", ""Priveleges_PrivilegeID"") VALUES (@userId, @privilegeId)";

                                        using (var insertCmd = new NpgsqlCommand(insertPrivilegeQuery, conn, transaction))
                                        {
                                            insertCmd.Parameters.AddWithValue("@userId", newUserId);
                                            insertCmd.Parameters.AddWithValue("@privilegeId", privilegeId);
                                            insertCmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }

                            transaction.Commit();

                            MessageBox.Show("Сотрудник успешно добавлен с привилегиями!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"Ошибка при добавлении сотрудника: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

    }
}
