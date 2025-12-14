namespace pgSQL.TabForms
{
    partial class AttestationUserControl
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
            examinationTextBox = new TextBox();
            courseWorkTextBox = new TextBox();
            insertRowButton = new Button();
            personComboBox = new ComboBox();
            subjectComboBox = new ComboBox();
            openFileDialog = new OpenFileDialog();
            label7 = new Label();
            label4 = new Label();
            courseWorkDatePicker = new DateTimePicker();
            label5 = new Label();
            examinationDatePicker = new DateTimePicker();
            label6 = new Label();
            SuspendLayout();
            // 
            // examinationTextBox
            // 
            examinationTextBox.Font = new Font("Corbel", 10.2F);
            examinationTextBox.Location = new Point(974, 330);
            examinationTextBox.Name = "examinationTextBox";
            examinationTextBox.PlaceholderText = "Экзаменационная оценка";
            examinationTextBox.Size = new Size(255, 28);
            examinationTextBox.TabIndex = 12;
            // 
            // courseWorkTextBox
            // 
            courseWorkTextBox.Font = new Font("Corbel", 10.2F);
            courseWorkTextBox.Location = new Point(974, 216);
            courseWorkTextBox.Name = "courseWorkTextBox";
            courseWorkTextBox.PlaceholderText = "Оценка по курсовой";
            courseWorkTextBox.Size = new Size(255, 28);
            courseWorkTextBox.TabIndex = 11;
            // 
            // insertRowButton
            // 
            insertRowButton.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            insertRowButton.Location = new Point(974, 446);
            insertRowButton.Margin = new Padding(4);
            insertRowButton.Name = "insertRowButton";
            insertRowButton.Size = new Size(255, 55);
            insertRowButton.TabIndex = 9;
            insertRowButton.Text = "Добавить строку";
            insertRowButton.UseVisualStyleBackColor = true;
            insertRowButton.Click += insertRowButton_Click;
            // 
            // personComboBox
            // 
            personComboBox.Font = new Font("Corbel", 10.2F);
            personComboBox.FormattingEnabled = true;
            personComboBox.Location = new Point(974, 94);
            personComboBox.Name = "personComboBox";
            personComboBox.Size = new Size(257, 29);
            personComboBox.TabIndex = 17;
            // 
            // subjectComboBox
            // 
            subjectComboBox.Font = new Font("Corbel", 10.2F);
            subjectComboBox.FormattingEnabled = true;
            subjectComboBox.Location = new Point(974, 160);
            subjectComboBox.Name = "subjectComboBox";
            subjectComboBox.Size = new Size(255, 29);
            subjectComboBox.TabIndex = 18;
            // 
            // openFileDialog
            // 
            openFileDialog.FileName = "openFileDialog1";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Corbel", 10.2F);
            label7.Location = new Point(974, 70);
            label7.Name = "label7";
            label7.Size = new Size(67, 21);
            label7.TabIndex = 39;
            label7.Text = "Студент";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Corbel", 10.2F);
            label4.Location = new Point(974, 136);
            label4.Name = "label4";
            label4.Size = new Size(102, 21);
            label4.TabIndex = 40;
            label4.Text = "Дисциплина";
            // 
            // courseWorkDatePicker
            // 
            courseWorkDatePicker.Font = new Font("Corbel", 10.2F);
            courseWorkDatePicker.Location = new Point(974, 275);
            courseWorkDatePicker.Name = "courseWorkDatePicker";
            courseWorkDatePicker.Size = new Size(255, 28);
            courseWorkDatePicker.TabIndex = 41;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Corbel", 10.2F);
            label5.Location = new Point(974, 251);
            label5.Name = "label5";
            label5.Size = new Size(161, 21);
            label5.TabIndex = 42;
            label5.Text = "Дата сдачи курсовой";
            // 
            // examinationDatePicker
            // 
            examinationDatePicker.Font = new Font("Corbel", 10.2F);
            examinationDatePicker.Location = new Point(974, 389);
            examinationDatePicker.Name = "examinationDatePicker";
            examinationDatePicker.Size = new Size(255, 28);
            examinationDatePicker.TabIndex = 43;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Corbel", 10.2F);
            label6.Location = new Point(974, 365);
            label6.Name = "label6";
            label6.Size = new Size(161, 21);
            label6.TabIndex = 44;
            label6.Text = "Дата сдачи экзамена";
            // 
            // AttestationUserControl
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label6);
            Controls.Add(examinationDatePicker);
            Controls.Add(label5);
            Controls.Add(courseWorkDatePicker);
            Controls.Add(label4);
            Controls.Add(label7);
            Controls.Add(subjectComboBox);
            Controls.Add(personComboBox);
            Controls.Add(examinationTextBox);
            Controls.Add(courseWorkTextBox);
            Controls.Add(insertRowButton);
            Name = "AttestationUserControl";
            Controls.SetChildIndex(insertRowButton, 0);
            Controls.SetChildIndex(courseWorkTextBox, 0);
            Controls.SetChildIndex(examinationTextBox, 0);
            Controls.SetChildIndex(personComboBox, 0);
            Controls.SetChildIndex(subjectComboBox, 0);
            Controls.SetChildIndex(label7, 0);
            Controls.SetChildIndex(label4, 0);
            Controls.SetChildIndex(courseWorkDatePicker, 0);
            Controls.SetChildIndex(label5, 0);
            Controls.SetChildIndex(examinationDatePicker, 0);
            Controls.SetChildIndex(label6, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox examinationTextBox;
        private TextBox courseWorkTextBox;
        private Button insertRowButton;
        private ComboBox personComboBox;
        private ComboBox subjectComboBox;
        private OpenFileDialog openFileDialog;
        private Label label7;
        private Label label4;
        private DateTimePicker courseWorkDatePicker;
        private Label label5;
        private DateTimePicker examinationDatePicker;
        private Label label6;
    }
}
