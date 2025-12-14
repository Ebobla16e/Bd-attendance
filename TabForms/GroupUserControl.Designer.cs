namespace pgSQL.TabForms
{
    partial class GroupUserControl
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
            groupTextBox = new TextBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // insertRowButton
            // 
            insertRowButton.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            insertRowButton.Location = new Point(976, 151);
            insertRowButton.Margin = new Padding(4);
            insertRowButton.Name = "insertRowButton";
            insertRowButton.Size = new Size(255, 55);
            insertRowButton.TabIndex = 50;
            insertRowButton.Text = "Добавить строку";
            insertRowButton.UseVisualStyleBackColor = true;
            insertRowButton.Click += insertRowButton_Click;
            // 
            // groupTextBox
            // 
            groupTextBox.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupTextBox.Location = new Point(976, 100);
            groupTextBox.Name = "groupTextBox";
            groupTextBox.PlaceholderText = "Название";
            groupTextBox.Size = new Size(255, 28);
            groupTextBox.TabIndex = 47;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.Location = new Point(976, 63);
            label6.Name = "label6";
            label6.Size = new Size(142, 21);
            label6.TabIndex = 46;
            label6.Text = "Справочник групп";
            // 
            // GroupUserControl
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(insertRowButton);
            Controls.Add(groupTextBox);
            Controls.Add(label6);
            Name = "GroupUserControl";
            Controls.SetChildIndex(label6, 0);
            Controls.SetChildIndex(groupTextBox, 0);
            Controls.SetChildIndex(insertRowButton, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button insertRowButton;
        private TextBox groupTextBox;
        private Label label6;
    }
}
