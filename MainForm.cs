using pgSQL.TabForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pgSQL
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            if (UserSession.CurrentUser.Login == "intern")
            {
                logButton.Visible = false;
                button1.Visible = false;
                button2.Visible = false;
                label6.Visible = false;
                label15.Visible = false;
                label16.Visible = false;

            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }

        private void AddUserControlToTabControl(TemplateUserControl ctrl, string name, string tableName)
        {
            foreach (TabPage tab in mainTabControl.TabPages)
            {
                if (tab.Text == name)
                {
                    mainTabControl.SelectedTab = tab;
                    return;
                }
            }

            TabPage tabPage = new TabPage(name);
            ctrl.SetParentTab(tabPage);
            ctrl.CloseRequest += (ctrl) =>
            {
                mainTabControl.TabPages.Remove(tabPage);
                ctrl.Dispose();
            };

            ctrl.Dock = DockStyle.Fill;
            ctrl.userControlLabel.Text = name;
            ctrl.tableName = tableName;
            tabPage.Controls.Add(ctrl);
            mainTabControl.TabPages.Add(tabPage);
            mainTabControl.SelectedTab = tabPage;
        }

        private void personTableButton_Click(object sender, EventArgs e)
        {
            PersonUserControl ctrl = new PersonUserControl();
            AddUserControlToTabControl(ctrl, "Студенты", "Person");
        }

        private void attestationTableButton_Click(object sender, EventArgs e)
        {
            AttestationUserControl ctrl = new AttestationUserControl();
            AddUserControlToTabControl(ctrl, "Аттестация", "Attestation");
        }

        private void attendanceTableButton_Click(object sender, EventArgs e)
        {
            AttendanceUserControl ctrl = new AttendanceUserControl();
            AddUserControlToTabControl(ctrl, "Посещаемость", "Attendance");
        }

        private void logButton_Click(object sender, EventArgs e)
        {
            LogUserControl ctrl = new LogUserControl();
            AddUserControlToTabControl(ctrl, "Лог", "log");
        }

        private void groupTableButton_Click(object sender, EventArgs e)
        {
            GroupUserControl ctrl = new GroupUserControl();
            AddUserControlToTabControl(ctrl, "Группы", "Group");
        }

        private void specialtyTableButton_Click(object sender, EventArgs e)
        {
            SpecialtyUserControl ctrl = new SpecialtyUserControl();
            AddUserControlToTabControl(ctrl, "Специальности", "Specialty");
        }

        private void subjectTableButton_Click(object sender, EventArgs e)
        {
            SubjectUserControl ctrl = new SubjectUserControl();
            AddUserControlToTabControl(ctrl, "Дисциплины", "Subject");
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            SearchUserControl ctrl = new SearchUserControl();
            AddUserControlToTabControl(ctrl, "ПОИСК", "");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Process.Start("calc.exe");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new AddUserForm().ShowDialog();
        }

        private void systemInfoButton_Click(object sender, EventArgs e)
        {
            new InfoForm().ShowDialog();
        }
    }
}
