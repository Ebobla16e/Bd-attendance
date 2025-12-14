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
    public partial class SearchUserControl : TemplateUserControl
    {
        public SearchUserControl()
        {
            InitializeComponent();

            deleteRowButton.Visible = false;
            saveButton.Visible = false;
            updateButton.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;

            tablesComboBox.Items.AddRange(new string[]{"Person", "Attestation", "Attendance", "Group", "Specialty", "Subject"});
            tablesComboBox.SelectedIndex = 0;
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            string tableName = tablesComboBox.SelectedItem.ToString();
            string searchTerm = searchTextBox.Text.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                MessageBox.Show("Введите текст для поиска");
                return;
            }

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    // Динамический запрос поиска по всем текстовым полям таблицы
                    string query = $@"
                    SELECT * FROM ""{tableName}""
                    WHERE ";

                    // Получаем список текстовых колонок в таблице
                    var columns = new List<string>();
                    using (var cmd = new NpgsqlCommand($@"
                    SELECT column_name 
                    FROM information_schema.columns 
                    WHERE table_name = '{tableName}' 
                    AND data_type IN ('character varying', 'text')", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            columns.Add(reader.GetString(0));
                        }
                    }

                    // Формируем условия поиска
                    if (columns.Count == 0)
                    {
                        MessageBox.Show("В выбранной таблице нет текстовых полей для поиска");
                        return;
                    }

                    var conditions = columns.Select(c => $@"""{c}"" ILIKE @searchTerm");
                    query += string.Join(" OR ", conditions);

                    // Выполняем поиск
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");

                        var adapter = new NpgsqlDataAdapter(cmd);
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        dataGridView.DataSource = dataTable;

                        if (dataTable.Rows.Count == 0)
                        {
                            MessageBox.Show("Ничего не найдено");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}");
            }
        }
    }
}
