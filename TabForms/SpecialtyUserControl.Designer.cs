namespace pgSQL.TabForms
{
    partial class SpecialtyUserControl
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
            nameIdTextBox = new TextBox();
            label6 = new Label();
            signTextBox = new TextBox();
            SuspendLayout();
            // 
            // insertRowButton
            // 
            insertRowButton.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            insertRowButton.Location = new Point(976, 175);
            insertRowButton.Margin = new Padding(4);
            insertRowButton.Name = "insertRowButton";
            insertRowButton.Size = new Size(255, 55);
            insertRowButton.TabIndex = 56;
            insertRowButton.Text = "Добавить строку";
            insertRowButton.UseVisualStyleBackColor = true;
            insertRowButton.Click += insertRowButton_Click;
            // 
            // nameIdTextBox
            // 
            nameIdTextBox.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            nameIdTextBox.Location = new Point(976, 100);
            nameIdTextBox.Name = "nameIdTextBox";
            nameIdTextBox.PlaceholderText = "Код";
            nameIdTextBox.Size = new Size(255, 28);
            nameIdTextBox.TabIndex = 55;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.Location = new Point(976, 66);
            label6.Name = "label6";
            label6.Size = new Size(217, 21);
            label6.TabIndex = 54;
            label6.Text = "Справочник специальностей";
            // 
            // signTextBox
            // 
            signTextBox.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            signTextBox.Location = new Point(976, 134);
            signTextBox.Name = "signTextBox";
            signTextBox.PlaceholderText = "Уровень подготовки";
            signTextBox.Size = new Size(255, 28);
            signTextBox.TabIndex = 57;
            // 
            // SpecialtyUserControl
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(signTextBox);
            Controls.Add(insertRowButton);
            Controls.Add(nameIdTextBox);
            Controls.Add(label6);
            Name = "SpecialtyUserControl";
            Controls.SetChildIndex(label6, 0);
            Controls.SetChildIndex(nameIdTextBox, 0);
            Controls.SetChildIndex(insertRowButton, 0);
            Controls.SetChildIndex(signTextBox, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button insertRowButton;
        private TextBox nameIdTextBox;
        private Label label6;
        private TextBox signTextBox;
    }
}
