namespace pgSQL
{
    partial class AddUserForm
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
            pictureBox = new PictureBox();
            registerButton = new Button();
            passwordTextBox = new TextBox();
            loginTextBox = new TextBox();
            label2 = new Label();
            label1 = new Label();
            firstNameTextBox = new TextBox();
            lastNameTextBox = new TextBox();
            label3 = new Label();
            label4 = new Label();
            middleNameTextBox = new TextBox();
            label5 = new Label();
            groupBox1 = new GroupBox();
            birthdayPicker = new DateTimePicker();
            label6 = new Label();
            textBox5 = new TextBox();
            addPhotoButton = new Button();
            privilegesCheckedListBox = new CheckedListBox();
            label7 = new Label();
            label8 = new Label();
            roleComboBox = new ComboBox();
            addRoleButton = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox
            // 
            pictureBox.Location = new Point(817, 74);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(278, 363);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.TabIndex = 16;
            pictureBox.TabStop = false;
            // 
            // registerButton
            // 
            registerButton.BackColor = Color.Gold;
            registerButton.Font = new Font("Corbel", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            registerButton.Location = new Point(817, 511);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(278, 135);
            registerButton.TabIndex = 15;
            registerButton.Text = "Сохранить";
            registerButton.UseVisualStyleBackColor = false;
            registerButton.Click += registerButton_Click;
            // 
            // passwordTextBox
            // 
            passwordTextBox.BorderStyle = BorderStyle.None;
            passwordTextBox.Font = new Font("Corbel", 12F);
            passwordTextBox.Location = new Point(33, 183);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(181, 25);
            passwordTextBox.TabIndex = 14;
            passwordTextBox.UseSystemPasswordChar = true;
            // 
            // loginTextBox
            // 
            loginTextBox.BorderStyle = BorderStyle.None;
            loginTextBox.Font = new Font("Corbel", 12F);
            loginTextBox.Location = new Point(33, 105);
            loginTextBox.Name = "loginTextBox";
            loginTextBox.Size = new Size(181, 25);
            loginTextBox.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Corbel", 13.8F, FontStyle.Bold);
            label2.Location = new Point(22, 152);
            label2.Name = "label2";
            label2.Size = new Size(90, 28);
            label2.TabIndex = 12;
            label2.Text = "Пароль";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Corbel", 13.8F, FontStyle.Bold);
            label1.Location = new Point(22, 74);
            label1.Name = "label1";
            label1.Size = new Size(75, 28);
            label1.TabIndex = 11;
            label1.Text = "Логин";
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.BorderStyle = BorderStyle.None;
            firstNameTextBox.Font = new Font("Corbel", 12F);
            firstNameTextBox.Location = new Point(24, 131);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(218, 25);
            firstNameTextBox.TabIndex = 20;
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.BorderStyle = BorderStyle.None;
            lastNameTextBox.Font = new Font("Corbel", 12F);
            lastNameTextBox.Location = new Point(24, 60);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(218, 25);
            lastNameTextBox.TabIndex = 19;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Corbel", 13.8F, FontStyle.Bold);
            label3.Location = new Point(13, 100);
            label3.Name = "label3";
            label3.Size = new Size(56, 28);
            label3.TabIndex = 18;
            label3.Text = "Имя";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Corbel", 13.8F, FontStyle.Bold);
            label4.Location = new Point(13, 29);
            label4.Name = "label4";
            label4.Size = new Size(107, 28);
            label4.TabIndex = 17;
            label4.Text = "Фамилия";
            // 
            // middleNameTextBox
            // 
            middleNameTextBox.BorderStyle = BorderStyle.None;
            middleNameTextBox.Font = new Font("Corbel", 12F);
            middleNameTextBox.Location = new Point(24, 201);
            middleNameTextBox.Name = "middleNameTextBox";
            middleNameTextBox.Size = new Size(218, 25);
            middleNameTextBox.TabIndex = 22;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Corbel", 13.8F, FontStyle.Bold);
            label5.Location = new Point(13, 170);
            label5.Name = "label5";
            label5.Size = new Size(108, 28);
            label5.TabIndex = 21;
            label5.Text = "Отчество";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.AppWorkspace;
            groupBox1.Controls.Add(birthdayPicker);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(lastNameTextBox);
            groupBox1.Controls.Add(middleNameTextBox);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(firstNameTextBox);
            groupBox1.Font = new Font("Corbel", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox1.Location = new Point(22, 239);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(269, 321);
            groupBox1.TabIndex = 23;
            groupBox1.TabStop = false;
            groupBox1.Text = "Личные данные";
            // 
            // birthdayPicker
            // 
            birthdayPicker.CalendarTitleBackColor = Color.YellowGreen;
            birthdayPicker.Location = new Point(24, 279);
            birthdayPicker.Name = "birthdayPicker";
            birthdayPicker.Size = new Size(218, 32);
            birthdayPicker.TabIndex = 29;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Corbel", 13.8F, FontStyle.Bold);
            label6.Location = new Point(13, 248);
            label6.Name = "label6";
            label6.Size = new Size(174, 28);
            label6.TabIndex = 23;
            label6.Text = "Дата рождения";
            // 
            // textBox5
            // 
            textBox5.BackColor = Color.Gold;
            textBox5.BorderStyle = BorderStyle.None;
            textBox5.Dock = DockStyle.Top;
            textBox5.Font = new Font("Corbel", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 204);
            textBox5.ForeColor = SystemColors.WindowText;
            textBox5.Location = new Point(0, 0);
            textBox5.Margin = new Padding(0);
            textBox5.MinimumSize = new Size(0, 55);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(1107, 55);
            textBox5.TabIndex = 24;
            textBox5.Text = "Добавление нового пользователя";
            textBox5.TextAlign = HorizontalAlignment.Center;
            // 
            // addPhotoButton
            // 
            addPhotoButton.Font = new Font("Corbel", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            addPhotoButton.Location = new Point(857, 440);
            addPhotoButton.Name = "addPhotoButton";
            addPhotoButton.Size = new Size(202, 43);
            addPhotoButton.TabIndex = 25;
            addPhotoButton.Text = "Добавить фото";
            addPhotoButton.UseVisualStyleBackColor = true;
            addPhotoButton.Click += addPhotoButton_Click;
            // 
            // privilegesCheckedListBox
            // 
            privilegesCheckedListBox.BackColor = SystemColors.Control;
            privilegesCheckedListBox.BorderStyle = BorderStyle.None;
            privilegesCheckedListBox.CheckOnClick = true;
            privilegesCheckedListBox.Font = new Font("Corbel", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            privilegesCheckedListBox.FormattingEnabled = true;
            privilegesCheckedListBox.Items.AddRange(new object[] { "Изменение своих данных", "Изменение данных других пользователей", "Изменение своих привилегий", "Изменение привилегий других пользователей", "Добавление пользователей", "Удаление пользователей", "Доступ к списку пользователей" });
            privilegesCheckedListBox.Location = new Point(321, 112);
            privilegesCheckedListBox.Margin = new Padding(10, 10, 10, 10);
            privilegesCheckedListBox.Name = "privilegesCheckedListBox";
            privilegesCheckedListBox.RightToLeft = RightToLeft.No;
            privilegesCheckedListBox.Size = new Size(472, 189);
            privilegesCheckedListBox.TabIndex = 26;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Corbel", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label7.Location = new Point(321, 74);
            label7.Name = "label7";
            label7.Size = new Size(138, 28);
            label7.TabIndex = 27;
            label7.Text = "Привилегии";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Corbel", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label8.Location = new Point(321, 409);
            label8.Name = "label8";
            label8.Size = new Size(186, 28);
            label8.TabIndex = 28;
            label8.Text = "Должность/Роль";
            // 
            // roleComboBox
            // 
            roleComboBox.Font = new Font("Corbel", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            roleComboBox.FormattingEnabled = true;
            roleComboBox.Location = new Point(321, 440);
            roleComboBox.Name = "roleComboBox";
            roleComboBox.Size = new Size(301, 32);
            roleComboBox.TabIndex = 29;
            // 
            // addRoleButton
            // 
            addRoleButton.Location = new Point(628, 440);
            addRoleButton.Name = "addRoleButton";
            addRoleButton.Size = new Size(32, 32);
            addRoleButton.TabIndex = 30;
            addRoleButton.Text = "+";
            addRoleButton.UseVisualStyleBackColor = true;
            addRoleButton.Click += addRoleButton_Click;
            // 
            // AddUserForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1107, 658);
            Controls.Add(addRoleButton);
            Controls.Add(roleComboBox);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(privilegesCheckedListBox);
            Controls.Add(addPhotoButton);
            Controls.Add(textBox5);
            Controls.Add(groupBox1);
            Controls.Add(pictureBox);
            Controls.Add(registerButton);
            Controls.Add(passwordTextBox);
            Controls.Add(loginTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddUserForm";
            Text = "AddUserForm";
            Load += AddUserForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox;
        private Button registerButton;
        private TextBox passwordTextBox;
        private TextBox loginTextBox;
        private Label label2;
        private Label label1;
        private TextBox firstNameTextBox;
        private TextBox lastNameTextBox;
        private Label label3;
        private Label label4;
        private TextBox middleNameTextBox;
        private Label label5;
        private GroupBox groupBox1;
        private Label label6;
        private TextBox textBox5;
        private Button addPhotoButton;
        private CheckedListBox privilegesCheckedListBox;
        private Label label7;
        private Label label8;
        private DateTimePicker birthdayPicker;
        private ComboBox roleComboBox;
        private Button addRoleButton;
    }
}