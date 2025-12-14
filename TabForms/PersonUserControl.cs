using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;   
using System.Windows.Forms;

namespace pgSQL.TabForms
{
    public partial class PersonUserControl : TemplateUserControl
    {
        //NpgsqlConnection conn = Database.GetConnection();

        byte[] photoBytes;

        public PersonUserControl()
        {

            InitializeComponent();
            LoadGroups();
            LoadSpecialty();

        }


        private void LoadGroups()
        {
            try
            {
                using (NpgsqlConnection conn = Database.GetConnection())
                {
                    string query = "SELECT \"GroupID\", \"Department\" FROM \"Group\" ORDER BY \"Department\"";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        DataTable dt = new DataTable();
                        NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                        da.Fill(dt);

                        groupComboBox.BeginUpdate();
                        groupComboBox.DisplayMember = "Department";
                        groupComboBox.ValueMember = "GroupID";
                        groupComboBox.DataSource = dt;
                        groupComboBox.EndUpdate();
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show($"Ошибка загрузки групп из БД: {ex.Message}",
                              "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                groupComboBox.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка при загрузке групп: {ex.Message}",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                groupComboBox.DataSource = null;
            }
        }


        private void LoadSpecialty()
        {
            try
            {
                using (NpgsqlConnection conn = Database.GetConnection())
                {
                    string query = "SELECT \"SpecialtyID\", \"NameID\", \"Sign\" FROM \"Specialty\" ORDER BY \"NameID\"";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        DataTable dt = new DataTable();
                        NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                        da.Fill(dt);

                        specialtyComboBox.BeginUpdate();
                        specialtyComboBox.DisplayMember = "NameID";
                        specialtyComboBox.ValueMember = "SpecialtyID";
                        specialtyComboBox.DataSource = dt;
                        specialtyComboBox.EndUpdate();
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show($"Ошибка загрузки специальностей из БД: {ex.Message}",
                              "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                groupComboBox.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка при загрузке специальностей: {ex.Message}",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                groupComboBox.DataSource = null;
            }
        }


        private async void insertRowButton_Click(object sender, EventArgs e)
        {
            // Минимальная валидация
            if (string.IsNullOrWhiteSpace(firstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(lastNameTextBox.Text))
            {
                MessageBox.Show("Заполните минимум Имя и Фамилию.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? enterNumber = null;

            var birthDate = birthdayPicker.Value.Date;
            var passportDate = passportDatePicker.Value.Date;

            int personId;
            using (var conn = Database.GetConnection())
            {
                await conn.OpenAsync();

                using (var cmd = new Npgsql.NpgsqlCommand(@"
            INSERT INTO ""Person""
                (""FirstName"", ""MiddleName"", ""LastName"",
                 ""Birth"", ""Place"", ""Address"", ""Phone"",
                 ""Picture"", ""Passport"", ""PassportDate"", ""Region"",
                 ""DocNumber"", ""Enter"", ""ISBN"", ""Comment"",
                 ""GroupID"", ""SpecialtyID"")
            VALUES
                (@FirstName, @MiddleName, @LastName,
                 @Birth, @Place, @Address, @Phone,
                 @Picture, @Passport, @PassportDate, @Region,
                 @DocNumber, @Enter, @ISBN, @Comment,
                 @GroupID, @SpecialtyID)
            RETURNING ""PersonID"";", conn))
                {
                    // Текстовые поля: передаём DBNull.Value, если пусто

                    cmd.Parameters.AddWithValue("@FirstName", firstNameTextBox.Text);
                    cmd.Parameters.AddWithValue("@MiddleName", middleNameTextBox.Text);
                    cmd.Parameters.AddWithValue("@LastName", lastNameTextBox.Text);

                    cmd.Parameters.AddWithValue("@Birth", birthDate); 
                    cmd.Parameters.AddWithValue("@Place", placeTextBox.Text);
                    cmd.Parameters.AddWithValue("@Address", addressTextBox.Text);
                    cmd.Parameters.AddWithValue("@Phone", phoneTextBox.Text);

                    // Picture: контролов у вас нет — ставим NULL
                    cmd.Parameters.AddWithValue("@Picture", photoBytes ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@Passport", passportTextBox.Text);
                    cmd.Parameters.AddWithValue("@PassportDate", passportDate);
                    cmd.Parameters.AddWithValue("@Region", regionTextBox.Text);
                    cmd.Parameters.AddWithValue("@DocNumber", docNumberTextBox.Text);
                    cmd.Parameters.AddWithValue("@Enter", Convert.ToInt32(enterTextBox.Text));

                    cmd.Parameters.AddWithValue("@ISBN", isbnTextBox.Text);
                    cmd.Parameters.AddWithValue("@Comment", commentTextBox.Text);

                    cmd.Parameters.AddWithValue("@GroupID", (int)groupComboBox.SelectedValue);
                    cmd.Parameters.AddWithValue("@SpecialtyID", (int)specialtyComboBox.SelectedValue);

                    var scalar = await cmd.ExecuteScalarAsync();
                    personId = Convert.ToInt32(scalar);

                    Database.LoadData(conn, "Person", dataGridView);

                }

                var logger = new Logger();
                var newPersonData = new
                {
                    FirstName = firstNameTextBox.Text,
                    MiddleName = middleNameTextBox.Text,
                    LastName = lastNameTextBox.Text,
                    Birth = birthDate,
                    Place = placeTextBox.Text,
                    Address = addressTextBox.Text,
                    Phone = phoneTextBox.Text,
                    Passport = passportTextBox.Text,
                    PassportDate = passportDate,
                    Region = regionTextBox.Text,
                    DocNumber = docNumberTextBox.Text,
                    Enter = enterNumber,
                    ISBN = isbnTextBox.Text,
                    Comment = commentTextBox.Text,
                    GroupID = (int?)null,
                    SpecialtyID = (int?)null
                };

                await logger.LogChangeAsync(
                    tableName: "Person",
                    operation: "INSERT",
                    recordId: personId.ToString(),
                    changedBy: Environment.UserName,
                    newData: newPersonData
                );
            }

            MessageBox.Show($"Персона добавлена. ID: {personId}", "Успешно",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            firstNameTextBox.Clear();
            middleNameTextBox.Clear();
            lastNameTextBox.Clear();
            phoneTextBox.Clear();
            placeTextBox.Clear();
            addressTextBox.Clear();
            passportTextBox.Clear();
            regionTextBox.Clear();
            docNumberTextBox.Clear();
            enterTextBox.Clear();
            isbnTextBox.Clear();
            commentTextBox.Clear();
            birthdayPicker.Value = DateTime.Today;
            passportDatePicker.Value = DateTime.Today;
        }

        private void addPhotoButton_Click(object sender, EventArgs e)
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
                        fs.ReadExactly(photoBytes, 0, (int)fs.Length);
                    }


                    MessageBox.Show("Фотография успешно загружена", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке фотографии: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
