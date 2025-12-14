namespace pgSQL.TabForms
{
    partial class SearchUserControl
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
            tablesComboBox = new ComboBox();
            searchTextBox = new TextBox();
            searchButton = new Button();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // tablesComboBox
            // 
            tablesComboBox.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            tablesComboBox.FormattingEnabled = true;
            tablesComboBox.Location = new Point(965, 143);
            tablesComboBox.Name = "tablesComboBox";
            tablesComboBox.Size = new Size(241, 29);
            tablesComboBox.TabIndex = 3;
            // 
            // searchTextBox
            // 
            searchTextBox.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            searchTextBox.Location = new Point(965, 207);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.Size = new Size(241, 28);
            searchTextBox.TabIndex = 4;
            // 
            // searchButton
            // 
            searchButton.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            searchButton.Location = new Point(965, 267);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(241, 46);
            searchButton.TabIndex = 5;
            searchButton.Text = "Найти";
            searchButton.UseVisualStyleBackColor = true;
            searchButton.Click += searchButton_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(965, 119);
            label4.Name = "label4";
            label4.Size = new Size(71, 21);
            label4.TabIndex = 6;
            label4.Text = "Таблица";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(965, 183);
            label5.Name = "label5";
            label5.Size = new Size(78, 21);
            label5.TabIndex = 7;
            label5.Text = "Значение";
            // 
            // SearchUserControl
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(searchButton);
            Controls.Add(searchTextBox);
            Controls.Add(tablesComboBox);
            Name = "SearchUserControl";
            Controls.SetChildIndex(tablesComboBox, 0);
            Controls.SetChildIndex(searchTextBox, 0);
            Controls.SetChildIndex(searchButton, 0);
            Controls.SetChildIndex(label4, 0);
            Controls.SetChildIndex(label5, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox tablesComboBox;
        private TextBox searchTextBox;
        private Button searchButton;
        private Label label4;
        private Label label5;
    }
}
