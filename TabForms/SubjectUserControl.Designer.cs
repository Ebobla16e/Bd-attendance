namespace pgSQL.TabForms
{
    partial class SubjectUserControl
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
            insertRowButton = new Button();
            codeTextBox = new TextBox();
            label6 = new Label();
            countHoursTextBox = new TextBox();
            SuspendLayout();
            // 
            // insertRowButton
            // 
            insertRowButton.Font = new Font("Corbel", 10.2F);
            insertRowButton.Location = new Point(973, 194);
            insertRowButton.Margin = new Padding(4);
            insertRowButton.Name = "insertRowButton";
            insertRowButton.Size = new Size(255, 55);
            insertRowButton.TabIndex = 53;
            insertRowButton.Text = "Добавить строку";
            insertRowButton.UseVisualStyleBackColor = true;
            insertRowButton.Click += insertRowButton_Click;
            // 
            // codeTextBox
            // 
            codeTextBox.Font = new Font("Corbel", 10.2F);
            codeTextBox.Location = new Point(973, 105);
            codeTextBox.Name = "codeTextBox";
            codeTextBox.PlaceholderText = "Код";
            codeTextBox.Size = new Size(255, 28);
            codeTextBox.TabIndex = 52;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Corbel", 10.2F);
            label6.Location = new Point(973, 71);
            label6.Name = "label6";
            label6.Size = new Size(105, 21);
            label6.TabIndex = 51;
            label6.Text = "Дисциплины";
            // 
            // countHoursTextBox
            // 
            countHoursTextBox.Font = new Font("Corbel", 10.2F);
            countHoursTextBox.Location = new Point(973, 139);
            countHoursTextBox.Name = "countHoursTextBox";
            countHoursTextBox.PlaceholderText = "Кол-во часов";
            countHoursTextBox.Size = new Size(255, 28);
            countHoursTextBox.TabIndex = 54;
            // 
            // SubjectUserControl
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(countHoursTextBox);
            Controls.Add(insertRowButton);
            Controls.Add(codeTextBox);
            Controls.Add(label6);
            Name = "SubjectUserControl";
            Controls.SetChildIndex(label6, 0);
            Controls.SetChildIndex(codeTextBox, 0);
            Controls.SetChildIndex(insertRowButton, 0);
            Controls.SetChildIndex(countHoursTextBox, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button insertRowButton;
        private TextBox codeTextBox;
        private Label label6;
        private TextBox countHoursTextBox;
    }
}
