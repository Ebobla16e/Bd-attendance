namespace pgSQL
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            Студенты = new TabPage();
            dataGridView1 = new DataGridView();
            Аттестация = new TabPage();
            dataGridView2 = new DataGridView();
            Посещаемость = new TabPage();
            dataGridView3 = new DataGridView();
            Группы = new TabPage();
            dataGridView4 = new DataGridView();
            Специальности = new TabPage();
            dataGridView5 = new DataGridView();
            Дисциплины = new TabPage();
            dataGridView6 = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            tabControl1.SuspendLayout();
            Студенты.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            Аттестация.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            Посещаемость.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            Группы.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView4).BeginInit();
            Специальности.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView5).BeginInit();
            Дисциплины.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView6).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Студенты);
            tabControl1.Controls.Add(Аттестация);
            tabControl1.Controls.Add(Посещаемость);
            tabControl1.Controls.Add(Группы);
            tabControl1.Controls.Add(Специальности);
            tabControl1.Controls.Add(Дисциплины);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(862, 558);
            tabControl1.TabIndex = 1;
            // 
            // Студенты
            // 
            Студенты.Controls.Add(dataGridView1);
            Студенты.Location = new Point(4, 29);
            Студенты.Name = "Студенты";
            Студенты.Padding = new Padding(3);
            Студенты.Size = new Size(854, 525);
            Студенты.TabIndex = 0;
            Студенты.Text = "Студенты";
            Студенты.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(6, 6);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(842, 513);
            dataGridView1.TabIndex = 0;
            // 
            // Аттестация
            // 
            Аттестация.Controls.Add(dataGridView2);
            Аттестация.Location = new Point(4, 29);
            Аттестация.Name = "Аттестация";
            Аттестация.Padding = new Padding(3);
            Аттестация.Size = new Size(854, 525);
            Аттестация.TabIndex = 1;
            Аттестация.Text = "Аттестация";
            Аттестация.UseVisualStyleBackColor = true;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(3, 3);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(848, 519);
            dataGridView2.TabIndex = 0;
            // 
            // Посещаемость
            // 
            Посещаемость.BackColor = Color.Tomato;
            Посещаемость.Controls.Add(dataGridView3);
            Посещаемость.Location = new Point(4, 29);
            Посещаемость.Name = "Посещаемость";
            Посещаемость.Size = new Size(854, 525);
            Посещаемость.TabIndex = 2;
            Посещаемость.Text = "Посещаемость";
            // 
            // dataGridView3
            // 
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Location = new Point(6, 6);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersWidth = 51;
            dataGridView3.Size = new Size(842, 513);
            dataGridView3.TabIndex = 1;
            // 
            // Группы
            // 
            Группы.Controls.Add(dataGridView4);
            Группы.Location = new Point(4, 29);
            Группы.Name = "Группы";
            Группы.Size = new Size(854, 525);
            Группы.TabIndex = 3;
            Группы.Text = "Группы";
            Группы.UseVisualStyleBackColor = true;
            // 
            // dataGridView4
            // 
            dataGridView4.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView4.Location = new Point(6, 6);
            dataGridView4.Name = "dataGridView4";
            dataGridView4.RowHeadersWidth = 51;
            dataGridView4.Size = new Size(842, 513);
            dataGridView4.TabIndex = 1;
            // 
            // Специальности
            // 
            Специальности.Controls.Add(dataGridView5);
            Специальности.Location = new Point(4, 29);
            Специальности.Name = "Специальности";
            Специальности.Size = new Size(854, 525);
            Специальности.TabIndex = 4;
            Специальности.Text = "Специальности";
            Специальности.UseVisualStyleBackColor = true;
            // 
            // dataGridView5
            // 
            dataGridView5.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView5.Location = new Point(6, 6);
            dataGridView5.Name = "dataGridView5";
            dataGridView5.RowHeadersWidth = 51;
            dataGridView5.Size = new Size(842, 513);
            dataGridView5.TabIndex = 1;
            // 
            // Дисциплины
            // 
            Дисциплины.Controls.Add(dataGridView6);
            Дисциплины.Location = new Point(4, 29);
            Дисциплины.Name = "Дисциплины";
            Дисциплины.Size = new Size(854, 525);
            Дисциплины.TabIndex = 5;
            Дисциплины.Text = "Дисциплины";
            Дисциплины.UseVisualStyleBackColor = true;
            // 
            // dataGridView6
            // 
            dataGridView6.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView6.Location = new Point(6, 6);
            dataGridView6.Name = "dataGridView6";
            dataGridView6.RowHeadersWidth = 51;
            dataGridView6.Size = new Size(842, 513);
            dataGridView6.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(22, 588);
            button1.Name = "button1";
            button1.Size = new Size(219, 29);
            button1.TabIndex = 2;
            button1.Text = "Сохранить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(336, 588);
            button2.Name = "button2";
            button2.Size = new Size(219, 29);
            button2.TabIndex = 3;
            button2.Text = "Удалить запись";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 637);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            Студенты.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            Аттестация.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            Посещаемость.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            Группы.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView4).EndInit();
            Специальности.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView5).EndInit();
            Дисциплины.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView6).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private TabControl tabControl1;
        private TabPage Студенты;
        private TabPage Аттестация;
        private DataGridView dataGridView1;
        private TabPage Посещаемость;
        private TabPage Группы;
        private TabPage Специальности;
        private DataGridView dataGridView2;
        private DataGridView dataGridView3;
        private DataGridView dataGridView4;
        private DataGridView dataGridView5;
        private TabPage Дисциплины;
        private DataGridView dataGridView6;
        private Button button1;
        private Button button2;
    }
}
