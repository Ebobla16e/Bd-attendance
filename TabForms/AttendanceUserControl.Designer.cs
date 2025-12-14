namespace pgSQL.TabForms
{
    partial class AttendanceUserControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            subjectComboBox = new ComboBox();
            personComboBox = new ComboBox();
            outTextBox = new TextBox();
            insertRowButton = new Button();
            documentTimePicker = new DateTimePicker();
            label4 = new Label();
            label6 = new Label();
            label7 = new Label();
            SuspendLayout();
            // 
            // subjectComboBox
            // 
            subjectComboBox.Font = new Font("Corbel", 10.2F);
            subjectComboBox.FormattingEnabled = true;
            subjectComboBox.Location = new Point(989, 143);
            subjectComboBox.Name = "subjectComboBox";
            subjectComboBox.Size = new Size(255, 29);
            subjectComboBox.TabIndex = 29;
            // 
            // personComboBox
            // 
            personComboBox.Font = new Font("Corbel", 10.2F);
            personComboBox.FormattingEnabled = true;
            personComboBox.Location = new Point(987, 82);
            personComboBox.Name = "personComboBox";
            personComboBox.Size = new Size(257, 29);
            personComboBox.TabIndex = 28;
            // 
            // outTextBox
            // 
            outTextBox.Font = new Font("Corbel", 10.2F);
            outTextBox.Location = new Point(987, 281);
            outTextBox.Name = "outTextBox";
            outTextBox.PlaceholderText = "Кол-во пропущенных часов";
            outTextBox.Size = new Size(255, 28);
            outTextBox.TabIndex = 21;
            // 
            // insertRowButton
            // 
            insertRowButton.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            insertRowButton.Location = new Point(987, 337);
            insertRowButton.Margin = new Padding(4);
            insertRowButton.Name = "insertRowButton";
            insertRowButton.Size = new Size(255, 55);
            insertRowButton.TabIndex = 20;
            insertRowButton.Text = "Добавить строку";
            insertRowButton.UseVisualStyleBackColor = true;
            insertRowButton.Click += insertRowButton_Click;
            // 
            // documentTimePicker
            // 
            documentTimePicker.Font = new Font("Corbel", 10.2F);
            documentTimePicker.Location = new Point(987, 215);
            documentTimePicker.Name = "documentTimePicker";
            documentTimePicker.Size = new Size(255, 28);
            documentTimePicker.TabIndex = 31;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Corbel", 10.2F);
            label4.Location = new Point(987, 191);
            label4.Name = "label4";
            label4.Size = new Size(175, 21);
            label4.TabIndex = 35;
            label4.Text = "Дата пропуска занятия";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Corbel", 10.2F);
            label6.Location = new Point(987, 58);
            label6.Name = "label6";
            label6.Size = new Size(67, 21);
            label6.TabIndex = 37;
            label6.Text = "Студент";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Corbel", 10.2F);
            label7.Location = new Point(989, 119);
            label7.Name = "label7";
            label7.Size = new Size(102, 21);
            label7.TabIndex = 38;
            label7.Text = "Дисциплина";
            // 
            // AttendanceUserControl
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(documentTimePicker);
            Controls.Add(subjectComboBox);
            Controls.Add(personComboBox);
            Controls.Add(outTextBox);
            Controls.Add(insertRowButton);
            Name = "AttendanceUserControl";
            Controls.SetChildIndex(insertRowButton, 0);
            Controls.SetChildIndex(outTextBox, 0);
            Controls.SetChildIndex(personComboBox, 0);
            Controls.SetChildIndex(subjectComboBox, 0);
            Controls.SetChildIndex(documentTimePicker, 0);
            Controls.SetChildIndex(label4, 0);
            Controls.SetChildIndex(label6, 0);
            Controls.SetChildIndex(label7, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox subjectComboBox;
        private ComboBox personComboBox;
        private TextBox outTextBox;
        private Button insertRowButton;
        private DateTimePicker documentTimePicker;
        private Label label4;
        private Label label6;
        private Label label7;
    }
}
