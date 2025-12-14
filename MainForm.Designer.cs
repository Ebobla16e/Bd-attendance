namespace pgSQL
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            tabControl1 = new TabControl();
            Main = new TabPage();
            label4 = new Label();
            label13 = new Label();
            searchButton = new Button();
            label12 = new Label();
            label8 = new Label();
            subjectTableButton = new Button();
            label9 = new Label();
            specialtyTableButton = new Button();
            label10 = new Label();
            groupTableButton = new Button();
            label3 = new Label();
            attendanceTableButton = new Button();
            label2 = new Label();
            label1 = new Label();
            attestationTableButton = new Button();
            personTableButton = new Button();
            Admin = new TabPage();
            label17 = new Label();
            button3 = new Button();
            label16 = new Label();
            button2 = new Button();
            label15 = new Label();
            button1 = new Button();
            label14 = new Label();
            systemInfoButton = new Button();
            label6 = new Label();
            logButton = new Button();
            mainTabControl = new TabControl();
            tabControl1.SuspendLayout();
            Main.SuspendLayout();
            Admin.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Main);
            tabControl1.Controls.Add(Admin);
            tabControl1.Dock = DockStyle.Top;
            tabControl1.Font = new Font("Corbel", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(3, 2, 3, 2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1178, 119);
            tabControl1.TabIndex = 0;
            // 
            // Main
            // 
            Main.BackColor = Color.MediumAquamarine;
            Main.Controls.Add(label4);
            Main.Controls.Add(label13);
            Main.Controls.Add(searchButton);
            Main.Controls.Add(label12);
            Main.Controls.Add(label8);
            Main.Controls.Add(subjectTableButton);
            Main.Controls.Add(label9);
            Main.Controls.Add(specialtyTableButton);
            Main.Controls.Add(label10);
            Main.Controls.Add(groupTableButton);
            Main.Controls.Add(label3);
            Main.Controls.Add(attendanceTableButton);
            Main.Controls.Add(label2);
            Main.Controls.Add(label1);
            Main.Controls.Add(attestationTableButton);
            Main.Controls.Add(personTableButton);
            Main.Location = new Point(4, 26);
            Main.Margin = new Padding(3, 2, 3, 2);
            Main.Name = "Main";
            Main.Padding = new Padding(3, 2, 3, 2);
            Main.Size = new Size(1170, 89);
            Main.TabIndex = 0;
            Main.Text = "Основное";
            // 
            // label4
            // 
            label4.BackColor = SystemColors.WindowText;
            label4.Location = new Point(454, 0);
            label4.Name = "label4";
            label4.Size = new Size(2, 80);
            label4.TabIndex = 23;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Corbel", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label13.Location = new Point(1101, 63);
            label13.Name = "label13";
            label13.Size = new Size(46, 17);
            label13.TabIndex = 22;
            label13.Text = "Поиск";
            // 
            // searchButton
            // 
            searchButton.BackgroundImage = (Image)resources.GetObject("searchButton.BackgroundImage");
            searchButton.BackgroundImageLayout = ImageLayout.Zoom;
            searchButton.Location = new Point(1089, 4);
            searchButton.Margin = new Padding(3, 2, 3, 2);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(74, 56);
            searchButton.TabIndex = 21;
            searchButton.UseVisualStyleBackColor = true;
            searchButton.Click += searchButton_Click;
            // 
            // label12
            // 
            label12.BackColor = SystemColors.WindowText;
            label12.Location = new Point(1043, 0);
            label12.Name = "label12";
            label12.Size = new Size(2, 80);
            label12.TabIndex = 20;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Corbel", 10.2F, FontStyle.Bold);
            label8.Location = new Point(820, 63);
            label8.Name = "label8";
            label8.Size = new Size(90, 17);
            label8.TabIndex = 17;
            label8.Text = "Дисциплины";
            // 
            // subjectTableButton
            // 
            subjectTableButton.BackgroundImage = (Image)resources.GetObject("subjectTableButton.BackgroundImage");
            subjectTableButton.BackgroundImageLayout = ImageLayout.Zoom;
            subjectTableButton.Location = new Point(826, 4);
            subjectTableButton.Margin = new Padding(3, 2, 3, 2);
            subjectTableButton.Name = "subjectTableButton";
            subjectTableButton.Size = new Size(74, 56);
            subjectTableButton.TabIndex = 16;
            subjectTableButton.UseVisualStyleBackColor = true;
            subjectTableButton.Click += subjectTableButton_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Corbel", 10.2F, FontStyle.Bold);
            label9.Location = new Point(670, 63);
            label9.Name = "label9";
            label9.Size = new Size(104, 17);
            label9.TabIndex = 14;
            label9.Text = "Специальности";
            // 
            // specialtyTableButton
            // 
            specialtyTableButton.BackgroundImage = (Image)resources.GetObject("specialtyTableButton.BackgroundImage");
            specialtyTableButton.BackgroundImageLayout = ImageLayout.Zoom;
            specialtyTableButton.Location = new Point(688, 4);
            specialtyTableButton.Margin = new Padding(3, 2, 3, 2);
            specialtyTableButton.Name = "specialtyTableButton";
            specialtyTableButton.Size = new Size(74, 56);
            specialtyTableButton.TabIndex = 13;
            specialtyTableButton.UseVisualStyleBackColor = true;
            specialtyTableButton.Click += specialtyTableButton_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Corbel", 10.2F, FontStyle.Bold);
            label10.Location = new Point(566, 63);
            label10.Name = "label10";
            label10.Size = new Size(55, 17);
            label10.TabIndex = 12;
            label10.Text = "Группы";
            // 
            // groupTableButton
            // 
            groupTableButton.BackgroundImage = (Image)resources.GetObject("groupTableButton.BackgroundImage");
            groupTableButton.BackgroundImageLayout = ImageLayout.Zoom;
            groupTableButton.Location = new Point(557, 4);
            groupTableButton.Margin = new Padding(3, 2, 3, 2);
            groupTableButton.Name = "groupTableButton";
            groupTableButton.Size = new Size(74, 56);
            groupTableButton.TabIndex = 11;
            groupTableButton.UseVisualStyleBackColor = true;
            groupTableButton.Click += groupTableButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Corbel", 10.2F, FontStyle.Bold);
            label3.Location = new Point(249, 63);
            label3.Name = "label3";
            label3.Size = new Size(99, 17);
            label3.TabIndex = 4;
            label3.Text = "Посещаемость";
            // 
            // attendanceTableButton
            // 
            attendanceTableButton.BackgroundImage = (Image)resources.GetObject("attendanceTableButton.BackgroundImage");
            attendanceTableButton.BackgroundImageLayout = ImageLayout.Zoom;
            attendanceTableButton.Location = new Point(263, 4);
            attendanceTableButton.Margin = new Padding(3, 2, 3, 2);
            attendanceTableButton.Name = "attendanceTableButton";
            attendanceTableButton.Size = new Size(74, 56);
            attendanceTableButton.TabIndex = 3;
            attendanceTableButton.UseVisualStyleBackColor = true;
            attendanceTableButton.Click += attendanceTableButton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Corbel", 10.2F, FontStyle.Bold);
            label2.Location = new Point(131, 63);
            label2.Name = "label2";
            label2.Size = new Size(77, 17);
            label2.TabIndex = 2;
            label2.Text = "Аттестация";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Corbel", 10.2F, FontStyle.Bold);
            label1.Location = new Point(24, 63);
            label1.Name = "label1";
            label1.Size = new Size(66, 17);
            label1.TabIndex = 1;
            label1.Text = "Студенты";
            // 
            // attestationTableButton
            // 
            attestationTableButton.BackgroundImage = (Image)resources.GetObject("attestationTableButton.BackgroundImage");
            attestationTableButton.BackgroundImageLayout = ImageLayout.Zoom;
            attestationTableButton.Location = new Point(134, 4);
            attestationTableButton.Margin = new Padding(3, 2, 3, 2);
            attestationTableButton.Name = "attestationTableButton";
            attestationTableButton.Size = new Size(74, 56);
            attestationTableButton.TabIndex = 1;
            attestationTableButton.UseVisualStyleBackColor = true;
            attestationTableButton.Click += attestationTableButton_Click;
            // 
            // personTableButton
            // 
            personTableButton.BackColor = Color.Transparent;
            personTableButton.BackgroundImage = (Image)resources.GetObject("personTableButton.BackgroundImage");
            personTableButton.BackgroundImageLayout = ImageLayout.Zoom;
            personTableButton.Location = new Point(19, 4);
            personTableButton.Margin = new Padding(3, 2, 3, 2);
            personTableButton.Name = "personTableButton";
            personTableButton.Size = new Size(74, 56);
            personTableButton.TabIndex = 0;
            personTableButton.TextAlign = ContentAlignment.BottomCenter;
            personTableButton.TextImageRelation = TextImageRelation.TextAboveImage;
            personTableButton.UseVisualStyleBackColor = false;
            personTableButton.Click += personTableButton_Click;
            // 
            // Admin
            // 
            Admin.BackColor = Color.Gray;
            Admin.Controls.Add(label17);
            Admin.Controls.Add(button3);
            Admin.Controls.Add(label16);
            Admin.Controls.Add(button2);
            Admin.Controls.Add(label15);
            Admin.Controls.Add(button1);
            Admin.Controls.Add(label14);
            Admin.Controls.Add(systemInfoButton);
            Admin.Controls.Add(label6);
            Admin.Controls.Add(logButton);
            Admin.Location = new Point(4, 26);
            Admin.Margin = new Padding(3, 2, 3, 2);
            Admin.Name = "Admin";
            Admin.Padding = new Padding(3, 2, 3, 2);
            Admin.Size = new Size(1170, 76);
            Admin.TabIndex = 1;
            Admin.Text = "Администрирование";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Corbel", 10.2F, FontStyle.Bold);
            label17.ForeColor = SystemColors.Window;
            label17.Location = new Point(932, 52);
            label17.Name = "label17";
            label17.Size = new Size(87, 17);
            label17.TabIndex = 25;
            label17.Text = "Калькулятор";
            // 
            // button3
            // 
            button3.BackgroundImage = (Image)resources.GetObject("button3.BackgroundImage");
            button3.BackgroundImageLayout = ImageLayout.Zoom;
            button3.Location = new Point(947, 4);
            button3.Margin = new Padding(3, 2, 3, 2);
            button3.Name = "button3";
            button3.Size = new Size(52, 45);
            button3.TabIndex = 24;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Corbel", 10.2F, FontStyle.Bold);
            label16.ForeColor = SystemColors.Window;
            label16.Location = new Point(344, 52);
            label16.Name = "label16";
            label16.Size = new Size(158, 17);
            label16.TabIndex = 9;
            label16.Text = "Добавить пользователя";
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.BackgroundImageLayout = ImageLayout.Zoom;
            button2.Location = new Point(394, 4);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(52, 45);
            button2.TabIndex = 8;
            button2.TextAlign = ContentAlignment.BottomCenter;
            button2.TextImageRelation = TextImageRelation.TextAboveImage;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Corbel", 10.2F, FontStyle.Bold);
            label15.ForeColor = SystemColors.Window;
            label15.Location = new Point(200, 52);
            label15.Name = "label15";
            label15.Size = new Size(95, 17);
            label15.TabIndex = 7;
            label15.Text = "Пользователи";
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Zoom;
            button1.Location = new Point(223, 4);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(52, 45);
            button1.TabIndex = 6;
            button1.TextAlign = ContentAlignment.BottomCenter;
            button1.TextImageRelation = TextImageRelation.TextAboveImage;
            button1.UseVisualStyleBackColor = false;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Corbel", 10.2F, FontStyle.Bold);
            label14.ForeColor = SystemColors.Window;
            label14.Location = new Point(1057, 52);
            label14.Name = "label14";
            label14.Size = new Size(70, 17);
            label14.TabIndex = 5;
            label14.Text = "О системе";
            // 
            // systemInfoButton
            // 
            systemInfoButton.BackColor = Color.Transparent;
            systemInfoButton.BackgroundImage = (Image)resources.GetObject("systemInfoButton.BackgroundImage");
            systemInfoButton.BackgroundImageLayout = ImageLayout.Zoom;
            systemInfoButton.Location = new Point(1065, 4);
            systemInfoButton.Margin = new Padding(3, 2, 3, 2);
            systemInfoButton.Name = "systemInfoButton";
            systemInfoButton.Size = new Size(52, 45);
            systemInfoButton.TabIndex = 4;
            systemInfoButton.TextAlign = ContentAlignment.BottomCenter;
            systemInfoButton.TextImageRelation = TextImageRelation.TextAboveImage;
            systemInfoButton.UseVisualStyleBackColor = false;
            systemInfoButton.Click += systemInfoButton_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Corbel", 10.2F, FontStyle.Bold);
            label6.ForeColor = SystemColors.Window;
            label6.Location = new Point(7, 52);
            label6.Name = "label6";
            label6.Size = new Size(119, 17);
            label6.TabIndex = 3;
            label6.Text = "Журнал действий";
            // 
            // logButton
            // 
            logButton.BackColor = Color.Transparent;
            logButton.BackgroundImage = (Image)resources.GetObject("logButton.BackgroundImage");
            logButton.BackgroundImageLayout = ImageLayout.Zoom;
            logButton.Location = new Point(35, 4);
            logButton.Margin = new Padding(3, 2, 3, 2);
            logButton.Name = "logButton";
            logButton.Size = new Size(52, 45);
            logButton.TabIndex = 2;
            logButton.TextAlign = ContentAlignment.BottomCenter;
            logButton.TextImageRelation = TextImageRelation.TextAboveImage;
            logButton.UseVisualStyleBackColor = false;
            logButton.Click += logButton_Click;
            // 
            // mainTabControl
            // 
            mainTabControl.Location = new Point(4, 123);
            mainTabControl.Margin = new Padding(3, 2, 3, 2);
            mainTabControl.Name = "mainTabControl";
            mainTabControl.SelectedIndex = 0;
            mainTabControl.Size = new Size(1144, 550);
            mainTabControl.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 703);
            Controls.Add(mainTabControl);
            Controls.Add(tabControl1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            Text = "Прикладное ПО деятельности деканата";
            FormClosing += MainForm_FormClosing;
            tabControl1.ResumeLayout(false);
            Main.ResumeLayout(false);
            Main.PerformLayout();
            Admin.ResumeLayout(false);
            Admin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage Main;
        private TabPage Admin;
        private Button personTableButton;
        private Button attestationTableButton;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button attendanceTableButton;
        private TabControl mainTabControl;
        private Label label6;
        private Button logButton;
        private Label label8;
        private Button subjectTableButton;
        private Label label9;
        private Button specialtyTableButton;
        private Label label10;
        private Button groupTableButton;
        private Label label13;
        private Button searchButton;
        private Label label12;
        private Label label14;
        private Button systemInfoButton;
        private Label label15;
        private Button button1;
        private Label label16;
        private Button button2;
        private Label label17;
        private Button button3;
        private Label label4;
    }
}