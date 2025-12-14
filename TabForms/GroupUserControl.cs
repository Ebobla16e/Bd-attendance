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
    public partial class GroupUserControl : TemplateUserControl
    {
        public GroupUserControl()
        {
            InitializeComponent();
            tableName = "Group";
        }

        private void insertRowButton_Click(object sender, EventArgs e)
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(groupTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите название группы!",
                              "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка длины названия
            if (groupTextBox.Text.Length > 4)
            {
                MessageBox.Show("Номер учебной группы слишком длинный (максимум 4 символа)!",
                              "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (NpgsqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO ""Group"" 
                           (""Department"") 
                           VALUES 
                           (@Department)
                           RETURNING ""GroupID""";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Department", groupTextBox.Text.Trim());

                        // Выполнение запроса
                        int newGroupId = (int)cmd.ExecuteScalar();

                        MessageBox.Show($"Группа добавлена с ID: {newGroupId}",
                                      "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Очистка формы после успешного добавления
                        groupTextBox.Clear();
                        Database.LoadData(conn, "Group", dataGridView);

                    }
                }
            }
            catch (NpgsqlException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Ошибка: Группа с таким названием уже существует.",
                              "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка: {ex.Message}",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
