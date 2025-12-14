using Npgsql;
using System.Data;
using System.Windows.Forms;

namespace pgSQL
{
    public partial class Form1 : Form
    {
        NpgsqlConnection conn = new NpgsqlConnection("Server=localhost;Port=5432;UserID=postgres;Password=1234;Database=kibirev;");

        Dictionary<string, NpgsqlDataAdapter> dataAdapters = new Dictionary<string, NpgsqlDataAdapter>();
        Dictionary<string, DataTable> dataTables = new Dictionary<string, DataTable>();

        public Form1()
        {
            InitializeComponent();
            conn.Open();
        }

        private void LoadData(string tableName, DataGridView dataGridView)
        {
            NpgsqlDataAdapter da = new NpgsqlDataAdapter($"SELECT * FROM \"{tableName}\"", conn);
            NpgsqlCommandBuilder cmdBuilder = new NpgsqlCommandBuilder(da);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataAdapters[tableName] = da;
            dataTables[tableName] = dt;
            dataGridView.DataSource = dt;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData("Person", dataGridView1);
            LoadData("Attestation", dataGridView2);
            LoadData("Attendance", dataGridView3);
            LoadData("Group", dataGridView4);
            LoadData("Specialty", dataGridView5);
            LoadData("Subject", dataGridView6);

            dataGridView1.Tag = "Person";
            dataGridView2.Tag = "Attestation";
            dataGridView3.Tag = "Attendance";
            dataGridView4.Tag = "Group";
            dataGridView5.Tag = "Specialty";
            dataGridView6.Tag = "Subject";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (var tableName in dataAdapters.Keys)
                {
                    var dataAdapter = dataAdapters[tableName];
                    var dataTable = dataTables[tableName];
                    dataAdapter.Update(dataTable);
                }
                MessageBox.Show("Изменения успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                var currentGrid = tabControl1.SelectedTab.Controls.OfType<DataGridView>().FirstOrDefault();
                if (currentGrid == null || currentGrid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Выберите строку для удаления.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string tableName = currentGrid.Tag.ToString();
                var adapter = dataAdapters[tableName];
                var table = dataTables[tableName];

                foreach (DataGridViewRow row in currentGrid.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        currentGrid.Rows.Remove(row);
                    }
                }
                MessageBox.Show("Удаление выполнено. Нажмите \"Сохранить изменения\" для подтверждения.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            conn.Close();
        }
    }
}
