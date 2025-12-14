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
    public partial class SpecialtyUserControl : TemplateUserControl
    {
        public SpecialtyUserControl()
        {
            InitializeComponent();
        }

        private void insertRowButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(nameIdTextBox.Text)) return;

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(
                        @"INSERT INTO ""Specialty"" (""NameID"", ""Sign"") VALUES (@NameID, @Sign)", conn))
                    {
                        cmd.Parameters.AddWithValue("@NameID", nameIdTextBox.Text);
                        cmd.Parameters.AddWithValue("@Sign", signTextBox.Text);
                        cmd.ExecuteNonQuery();
                        nameIdTextBox.Clear();
                        signTextBox.Clear();
                        Database.LoadData(conn, "Specialty", dataGridView);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
