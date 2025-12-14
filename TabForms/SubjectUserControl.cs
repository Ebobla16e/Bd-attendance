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
    public partial class SubjectUserControl : TemplateUserControl
    {
        public SubjectUserControl()
        {
            InitializeComponent();
        }

        private void insertRowButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(
                        @"INSERT INTO ""Subject"" (""Code"", ""CountHours"") VALUES (@Code, @CountHours)", conn))
                    {
                        cmd.Parameters.AddWithValue("@Code", codeTextBox.Text);
                        cmd.Parameters.AddWithValue("@CountHours", Convert.ToInt32(countHoursTextBox.Text));
                        cmd.ExecuteNonQuery();
                        codeTextBox.Clear();
                        countHoursTextBox.Clear();
                        Database.LoadData(conn, "Subject", dataGridView);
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
