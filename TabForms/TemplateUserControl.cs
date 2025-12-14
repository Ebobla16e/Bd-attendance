using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace pgSQL.TabForms
{
    public partial class TemplateUserControl : UserControl
    {
        private object? _previousValue;
        private int _previousRowIndex;
        private int _previousColumnIndex;

        private Form windowForm;
        private TabPage tabPage;
        private bool toggleView = false;
        private readonly Logger _logger = new Logger(); // Добавляем логгер

        public string tableName;

        public event Action<TemplateUserControl> CloseRequest;

        public TemplateUserControl()
        {
            InitializeComponent();

            dataGridView.SelectionChanged += DataGridView_SelectionChanged;
            dataGridView.CellBeginEdit += DataGridView_CellBeginEdit;
            dataGridView.CellValueChanged += DataGridView_CellValueChanged;
            dataGridView.UserAddedRow += DataGridView_UserAddedRow;

        }

        private void DataGridView_SelectionChanged(object sender, EventArgs e)
        {
            richTextBox.Clear();

            foreach (DataGridViewCell cell in dataGridView.SelectedCells)
            {
                string cellValue = cell.Value?.ToString() ?? "NULL";

                richTextBox.AppendText(cellValue);
            }
        }


        private void DataGridView_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            _previousRowIndex = e.RowIndex;
            _previousColumnIndex = e.ColumnIndex;
            _previousValue = dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
        }

        // Обработчик изменения значения ячейки
        private async void DataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var changedRow = dataGridView.Rows[e.RowIndex];
            var changedColumn = dataGridView.Columns[e.ColumnIndex];

            var newValue = changedRow.Cells[e.ColumnIndex].Value?.ToString() ?? "NULL";
            var oldValue = (_previousRowIndex == e.RowIndex && _previousColumnIndex == e.ColumnIndex)
                ? _previousValue?.ToString() ?? "NULL"
                : "UNKNOWN";

            await _logger.LogChangeAsync(
                tableName: tableName,
                operation: "UPDATE",
                recordId: changedRow.Cells[0].Value?.ToString() ?? "0",
                changedBy: Environment.UserName,
                oldData: new { Column = changedColumn.HeaderText, Value = oldValue },
                newData: new { Column = changedColumn.HeaderText, Value = newValue }
            );
        }

        // Обработчик добавления строки
        private async void DataGridView_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            var newRow = e.Row;
            await _logger.LogChangeAsync(
                tableName: tableName,
                operation: "INSERT",
                recordId: newRow.Cells[0].Value?.ToString() ?? "0",
                changedBy: Environment.UserName,
                newData: GetRowData(newRow)
            );
        }

        // Вспомогательный метод для получения данных строки
        private Dictionary<string, object> GetRowData(DataGridViewRow row)
        {
            var rowData = new Dictionary<string, object>();
            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell.OwningColumn.Visible)
                    rowData[cell.OwningColumn.HeaderText] = cell.Value ?? "NULL";
            }
            return rowData;
        }

        // Остальные методы остаются без изменений
        public void SetParentTab(TabPage tabPage)
        {
            this.tabPage = tabPage;
        }

        private void toggleViewButton_Click(object sender, EventArgs e)
        {
            if (this.Parent is TabPage)
            {
                if (windowForm != null) return;

                windowForm = new Form
                {
                    ClientSize = this.Size,
                    StartPosition = FormStartPosition.CenterScreen,
                    FormBorderStyle = FormBorderStyle.Sizable,
                };

                windowForm.FormClosing += (s, e) =>
                {
                    if (!toggleView) CloseRequest?.Invoke(this);
                };

                tabPage?.Controls.Remove(this);
                windowForm.Controls.Add(this);
                this.Dock = DockStyle.Fill;

                windowForm.Show();
            }
            else
            {
                if (!this.IsDisposed && tabPage != null)
                {
                    if (tabPage == null) return;

                    toggleView = true;

                    windowForm?.Controls.Remove(this);
                    windowForm?.Close();

                    this.Dock = DockStyle.Fill;
                    tabPage.Controls.Add(this);

                    windowForm = null;
                    toggleView = false;
                }
            }
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            CloseRequest?.Invoke(this);
            windowForm?.Close();
            this.Dispose();
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                try
                {
                    Database.LoadData(conn, tableName, dataGridView);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Таблица не найдена", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();

                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (row.IsNewRow) continue;

                    try
                    {
                        string idColumn = dataGridView.Columns[0].Name;
                        object idValue = row.Cells[0].Value;

                        if (idValue == null || idValue == DBNull.Value || string.IsNullOrWhiteSpace(idValue.ToString()))
                        {
                            // INSERT
                            var columnNames = new List<string>();
                            var paramNames = new List<string>();
                            var parameters = new List<NpgsqlParameter>();

                            for (int i = 1; i < dataGridView.Columns.Count; i++)
                            {
                                string colName = dataGridView.Columns[i].Name;
                                object value = row.Cells[i].Value ?? DBNull.Value;

                                columnNames.Add($"\"{colName}\"");
                                paramNames.Add($"@{colName}");
                                parameters.Add(new NpgsqlParameter(colName, value));
                            }

                            string insertQuery = $"INSERT INTO \"{tableName}\" ({string.Join(", ", columnNames)}) VALUES ({string.Join(", ", paramNames)})";
                            using (var cmd = new NpgsqlCommand(insertQuery, conn))
                            {
                                cmd.Parameters.AddRange(parameters.ToArray());
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // UPDATE
                            int id = Convert.ToInt32(idValue);
                            var setClauses = new List<string>();
                            var parameters = new List<NpgsqlParameter>();

                            for (int i = 1; i < dataGridView.Columns.Count; i++)
                            {
                                string colName = dataGridView.Columns[i].Name;
                                object value = row.Cells[i].Value ?? DBNull.Value;

                                setClauses.Add($"\"{colName}\" = @{colName}");
                                parameters.Add(new NpgsqlParameter(colName, value));
                            }

                            string updateQuery = $"UPDATE \"{tableName}\" SET {string.Join(", ", setClauses)} WHERE \"{idColumn}\" = @id";
                            using (var cmd = new NpgsqlCommand(updateQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("id", id);
                                cmd.Parameters.AddRange(parameters.ToArray());
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при сохранении строки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                Database.LoadData(conn, tableName, dataGridView);
                MessageBox.Show("Изменения сохранены.", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void TemplateUserControl_Load(object sender, EventArgs e)
        {
            try
            {
                using (NpgsqlConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    Database.LoadData(conn, tableName, dataGridView);
                    Database.ApplyComboBoxes(dataGridView, tableName);
                    dataGridView.Columns[0].Width = 40;

                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Таблица не найдена", "Ошибка",
                //MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void deleteRowButton_Click(object sender, EventArgs e)
        {
            // Проверяем, есть ли выделенные строки
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для удаления", "Информация",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Получаем выделенную строку
            DataGridViewRow selectedRow = dataGridView.SelectedRows[0];

            // Проверяем, что строка не является новой (недобавленной)
            if (selectedRow.IsNewRow)
            {
                MessageBox.Show("Невозможно удалить новую строку", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Получаем ID записи (предполагаем, что первый столбец - это ID)
            string recordId = selectedRow.Cells[0].Value?.ToString();

            if (string.IsNullOrEmpty(recordId))
            {
                MessageBox.Show("Не удалось определить ID записи", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Запрашиваем подтверждение
            var confirmResult = MessageBox.Show("Вы уверены, что хотите удалить эту запись?",
                                              "Подтверждение удаления",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            if (confirmResult != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Логируем удаление перед выполнением
                var oldData = GetRowData(selectedRow); // Метод из предыдущего кода

                // Удаляем из базы данных
                using (NpgsqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string idColumn = dataGridView.Columns[0].Name;
                    string deleteQuery = $"DELETE FROM \"{tableName}\" WHERE \"{idColumn}\" = @id";

                    using (var cmd = new NpgsqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("id", Convert.ToInt32(recordId));
                        cmd.ExecuteNonQuery();
                    }
                }

                // Удаляем из DataGridView
                dataGridView.Rows.Remove(selectedRow);

                MessageBox.Show("Запись успешно удалена", "Успех",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении записи: {ex.Message}", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            await _logger.LogChangeAsync(
                tableName: tableName,
                operation: "DELETE",
                recordId: selectedRow.Cells[0].Value?.ToString() ?? "0",
                changedBy: Environment.UserName,
                oldData: GetRowData(selectedRow)
            );
        }

        private void wordReportButton_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для отчёта.");
                return;
            }

            var row = dataGridView.SelectedRows[0];
            var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"{tableName}_запись.docx");

            using var doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document(new Body());
            var body = mainPart.Document.Body;

            body.Append(new Paragraph(new Run(new Text($"Отчёт о записи из таблицы: {tableName}"))));
            body.Append(new Paragraph(new Run(new Text(" "))));

            var table = new Table();
            var borders = new TableProperties(new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 6 },
                new BottomBorder { Val = BorderValues.Single, Size = 6 },
                new LeftBorder { Val = BorderValues.Single, Size = 6 },
                new RightBorder { Val = BorderValues.Single, Size = 6 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 6 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 6 }));
            table.AppendChild(borders);

            for (int i = 0; i < dataGridView.Columns.Count; i++)
            {
                var name = dataGridView.Columns[i].HeaderText;
                var value = row.Cells[i].Value?.ToString() ?? "";

                var tableRow = new TableRow();
                tableRow.Append(
                    new TableCell(new Paragraph(new Run(new Text(name)))),
                    new TableCell(new Paragraph(new Run(new Text(value))))
                );

                table.Append(tableRow);
            }

            body.Append(table);
            //doc.Close();

            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
        }

        private void excelReportButton_Click(object sender, EventArgs e)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add(tableName);

            for (int i = 0; i < dataGridView.Columns.Count; i++)
                ws.Cell(1, i + 1).Value = dataGridView.Columns[i].HeaderText;

            int row = 2;
            foreach (DataGridViewRow dgRow in dataGridView.Rows)
            {
                if (dgRow.IsNewRow) continue;
                for (int col = 0; col < dataGridView.Columns.Count; col++)
                {
                    ws.Cell(row, col + 1).SetValue(dgRow.Cells[col].Value?.ToString() ?? "");
                }
                row++;
            }

            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"{tableName}_отчёт.xlsx");
            workbook.SaveAs(filePath);

            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
        }


    }
}