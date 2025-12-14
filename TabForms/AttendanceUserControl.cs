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
    public partial class AttendanceUserControl : TemplateUserControl
    {
        public AttendanceUserControl()
        {
            InitializeComponent();
            LoadPersons();
            LoadSubjects();

        }


        private void LoadPersons()
        {
            try
            {
                using (NpgsqlConnection conn = Database.GetConnection())
                {
                    // Формируем ФИО на стороне SQL
                    string query = @"
                SELECT ""PersonID"",
                       (COALESCE(""LastName"",'') || ' ' ||
                        COALESCE(""FirstName"",'') || ' ' ||
                        COALESCE(""MiddleName"",'')) AS ""FullName""
                FROM ""Person""
                ORDER BY ""LastName"", ""FirstName"", ""MiddleName""";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        DataTable dt = new DataTable();
                        new NpgsqlDataAdapter(cmd).Fill(dt);

                        personComboBox.BeginUpdate();
                        personComboBox.DisplayMember = "FullName";
                        personComboBox.ValueMember = "PersonID";
                        personComboBox.DataSource = dt;
                        personComboBox.EndUpdate();
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show($"Ошибка загрузки персон из БД: {ex.Message}",
                    "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                personComboBox.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка при загрузке персон: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                personComboBox.DataSource = null;
            }
        }



        private void LoadSubjects()
        {
            try
            {
                using (NpgsqlConnection conn = Database.GetConnection())
                {
                    string query = "SELECT \"SubjectID\", \"Code\" FROM \"Subject\" ORDER BY \"SubjectID\"";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        DataTable dt = new DataTable();
                        NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                        da.Fill(dt);

                        subjectComboBox.BeginUpdate();
                        subjectComboBox.DisplayMember = "Code";
                        subjectComboBox.ValueMember = "SubjectID";
                        subjectComboBox.DataSource = dt;
                        subjectComboBox.EndUpdate();
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show($"Ошибка загрузки специальностей из БД: {ex.Message}",
                              "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                subjectComboBox.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка при загрузке специальностей: {ex.Message}",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                subjectComboBox.DataSource = null;
            }
        }


        private void insertRowButton_Click(object sender, EventArgs e)
        {
            // Обязательные поля
            if (personComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите персону.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (subjectComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите предмет.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(outTextBox.Text))
            {
                MessageBox.Show("Поле «Out» обязательно.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(outTextBox.Text, out int outValue))
            {
                MessageBox.Show("Поле «Out» должно быть целым числом.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime docDate = documentTimePicker.Value.Date;

            try
            {
                using (NpgsqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                INSERT INTO ""Attendance""
                    (""Document"", ""Out"", ""PersonID"", ""SubjectID"")
                VALUES
                    (@Document, @Out, @PersonID, @SubjectID)
                RETURNING ""AttendanceID"";";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Document", docDate);
                        cmd.Parameters.AddWithValue("@Out", outValue);
                        cmd.Parameters.AddWithValue("@PersonID", (int)personComboBox.SelectedValue);
                        cmd.Parameters.AddWithValue("@SubjectID", (int)subjectComboBox.SelectedValue);

                        int newId = Convert.ToInt32(cmd.ExecuteScalar());

                        MessageBox.Show($"Запись добавлена. ID: {newId}",
                            "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Database.LoadData(conn, "Attendance", dataGridView);
                        personComboBox.SelectedIndex = -1;
                        subjectComboBox.SelectedIndex = -1;
                        outTextBox.Clear();
                        documentTimePicker.Value = DateTime.Today;
                    }
                }
            }
            catch (Npgsql.PostgresException ex) when (ex.SqlState == "23503") // FK violation
            {
                MessageBox.Show("Неверная персона или предмет (нарушение внешнего ключа).",
                    "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Npgsql.PostgresException ex)
            {
                MessageBox.Show($"Ошибка БД: {ex.MessageText}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
