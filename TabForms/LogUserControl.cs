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
    public partial class LogUserControl : TemplateUserControl
    {
        public LogUserControl()
        {
            InitializeComponent();
            tableName = "log";
            dataGridView.Width = 1100;
        }
    }
}
