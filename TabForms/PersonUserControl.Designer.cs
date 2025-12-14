namespace pgSQL.TabForms
{
    partial class PersonUserControl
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
            lastNameTextBox = new TextBox();
            firstNameTextBox = new TextBox();
            middleNameTextBox = new TextBox();
            phoneTextBox = new TextBox();
            placeTextBox = new TextBox();
            addressTextBox = new TextBox();
            docNumberTextBox = new TextBox();
            passportTextBox = new TextBox();
            regionTextBox = new TextBox();
            enterTextBox = new TextBox();
            isbnTextBox = new TextBox();
            commentTextBox = new TextBox();
            birthdayPicker = new DateTimePicker();
            passportDatePicker = new DateTimePicker();
            label4 = new Label();
            label5 = new Label();
            addPhotoButton = new Button();
            groupComboBox = new ComboBox();
            specialtyComboBox = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            SuspendLayout();
            // 
            // userControlLabel
            // 
            userControlLabel.Margin = new Padding(6, 0, 6, 0);
            // 
            // insertRowButton
            // 
            insertRowButton.BackColor = Color.MediumAquamarine;
            insertRowButton.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            insertRowButton.Location = new Point(1027, 649);
            insertRowButton.Margin = new Padding(4);
            insertRowButton.Name = "insertRowButton";
            insertRowButton.Size = new Size(255, 43);
            insertRowButton.TabIndex = 2;
            insertRowButton.Text = "Добавить строку";
            insertRowButton.UseVisualStyleBackColor = false;
            insertRowButton.Click += insertRowButton_Click;
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Font = new Font("Corbel", 10.2F);
            lastNameTextBox.Location = new Point(1027, 56);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.PlaceholderText = "Фамилия";
            lastNameTextBox.Size = new Size(255, 28);
            lastNameTextBox.TabIndex = 4;
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Font = new Font("Corbel", 10.2F);
            firstNameTextBox.Location = new Point(1029, 90);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.PlaceholderText = "Имя";
            firstNameTextBox.Size = new Size(255, 28);
            firstNameTextBox.TabIndex = 6;
            // 
            // middleNameTextBox
            // 
            middleNameTextBox.Font = new Font("Corbel", 10.2F);
            middleNameTextBox.Location = new Point(1029, 124);
            middleNameTextBox.Name = "middleNameTextBox";
            middleNameTextBox.PlaceholderText = "Отчество";
            middleNameTextBox.Size = new Size(255, 28);
            middleNameTextBox.TabIndex = 7;
            // 
            // phoneTextBox
            // 
            phoneTextBox.Font = new Font("Corbel", 10.2F);
            phoneTextBox.Location = new Point(1027, 260);
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.PlaceholderText = "Номер телефона";
            phoneTextBox.Size = new Size(255, 28);
            phoneTextBox.TabIndex = 8;
            // 
            // placeTextBox
            // 
            placeTextBox.Font = new Font("Corbel", 10.2F);
            placeTextBox.Location = new Point(1027, 192);
            placeTextBox.Name = "placeTextBox";
            placeTextBox.PlaceholderText = "Место рождения";
            placeTextBox.Size = new Size(255, 28);
            placeTextBox.TabIndex = 9;
            // 
            // addressTextBox
            // 
            addressTextBox.Font = new Font("Corbel", 10.2F);
            addressTextBox.Location = new Point(1027, 226);
            addressTextBox.Name = "addressTextBox";
            addressTextBox.PlaceholderText = "Домашний адрес";
            addressTextBox.Size = new Size(255, 28);
            addressTextBox.TabIndex = 10;
            // 
            // docNumberTextBox
            // 
            docNumberTextBox.Font = new Font("Corbel", 10.2F);
            docNumberTextBox.Location = new Point(1027, 442);
            docNumberTextBox.Name = "docNumberTextBox";
            docNumberTextBox.PlaceholderText = "Номер приказа о зачислении";
            docNumberTextBox.Size = new Size(255, 28);
            docNumberTextBox.TabIndex = 12;
            // 
            // passportTextBox
            // 
            passportTextBox.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            passportTextBox.Location = new Point(1027, 338);
            passportTextBox.Name = "passportTextBox";
            passportTextBox.PlaceholderText = "Номер паспорта";
            passportTextBox.Size = new Size(255, 28);
            passportTextBox.TabIndex = 13;
            // 
            // regionTextBox
            // 
            regionTextBox.Font = new Font("Corbel", 10.2F);
            regionTextBox.Location = new Point(1027, 408);
            regionTextBox.Name = "regionTextBox";
            regionTextBox.PlaceholderText = "Кем выдан паспорт";
            regionTextBox.Size = new Size(255, 28);
            regionTextBox.TabIndex = 14;
            // 
            // enterTextBox
            // 
            enterTextBox.Font = new Font("Corbel", 10.2F);
            enterTextBox.Location = new Point(1027, 476);
            enterTextBox.Name = "enterTextBox";
            enterTextBox.PlaceholderText = "Номер студенческого билета";
            enterTextBox.Size = new Size(255, 28);
            enterTextBox.TabIndex = 15;
            // 
            // isbnTextBox
            // 
            isbnTextBox.Font = new Font("Corbel", 10.2F);
            isbnTextBox.Location = new Point(1027, 510);
            isbnTextBox.Name = "isbnTextBox";
            isbnTextBox.PlaceholderText = "Номер читательского билета";
            isbnTextBox.Size = new Size(255, 28);
            isbnTextBox.TabIndex = 16;
            // 
            // commentTextBox
            // 
            commentTextBox.Font = new Font("Corbel", 10.2F);
            commentTextBox.Location = new Point(1027, 544);
            commentTextBox.Name = "commentTextBox";
            commentTextBox.PlaceholderText = "Комментарий";
            commentTextBox.Size = new Size(255, 28);
            commentTextBox.TabIndex = 17;
            // 
            // birthdayPicker
            // 
            birthdayPicker.CalendarFont = new Font("Segoe UI", 10F);
            birthdayPicker.CalendarTitleBackColor = Color.YellowGreen;
            birthdayPicker.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            birthdayPicker.Location = new Point(1029, 158);
            birthdayPicker.Name = "birthdayPicker";
            birthdayPicker.Size = new Size(255, 28);
            birthdayPicker.TabIndex = 30;
            // 
            // passportDatePicker
            // 
            passportDatePicker.CalendarFont = new Font("Segoe UI", 10F);
            passportDatePicker.CalendarTitleBackColor = Color.YellowGreen;
            passportDatePicker.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            passportDatePicker.Location = new Point(1027, 372);
            passportDatePicker.Name = "passportDatePicker";
            passportDatePicker.Size = new Size(255, 28);
            passportDatePicker.TabIndex = 31;
            // 
            // label4
            // 
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Corbel", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(948, 150);
            label4.Name = "label4";
            label4.Size = new Size(78, 36);
            label4.TabIndex = 32;
            label4.Text = "Дата\r\nрождения";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Corbel", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(934, 365);
            label5.Name = "label5";
            label5.Size = new Size(92, 40);
            label5.TabIndex = 33;
            label5.Text = "Дата выдачи\r\nпаспорта";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // addPhotoButton
            // 
            addPhotoButton.Font = new Font("Corbel", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            addPhotoButton.Location = new Point(1027, 294);
            addPhotoButton.Name = "addPhotoButton";
            addPhotoButton.Size = new Size(255, 28);
            addPhotoButton.TabIndex = 34;
            addPhotoButton.Text = "Добавить фото";
            addPhotoButton.UseVisualStyleBackColor = true;
            addPhotoButton.Click += addPhotoButton_Click;
            // 
            // groupComboBox
            // 
            groupComboBox.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupComboBox.FormattingEnabled = true;
            groupComboBox.Location = new Point(1027, 578);
            groupComboBox.Name = "groupComboBox";
            groupComboBox.Size = new Size(255, 29);
            groupComboBox.TabIndex = 35;
            // 
            // specialtyComboBox
            // 
            specialtyComboBox.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            specialtyComboBox.FormattingEnabled = true;
            specialtyComboBox.Location = new Point(1027, 613);
            specialtyComboBox.Name = "specialtyComboBox";
            specialtyComboBox.Size = new Size(255, 29);
            specialtyComboBox.TabIndex = 36;
            // 
            // label6
            // 
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Corbel", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.Location = new Point(968, 583);
            label6.Name = "label6";
            label6.Size = new Size(55, 24);
            label6.TabIndex = 37;
            label6.Text = "Группа";
            // 
            // label7
            // 
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Corbel", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label7.Location = new Point(946, 607);
            label7.Name = "label7";
            label7.Size = new Size(77, 35);
            label7.TabIndex = 38;
            label7.Text = "Специаль-\r\nность";
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // PersonUserControl
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(specialtyComboBox);
            Controls.Add(groupComboBox);
            Controls.Add(addPhotoButton);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(passportDatePicker);
            Controls.Add(birthdayPicker);
            Controls.Add(commentTextBox);
            Controls.Add(isbnTextBox);
            Controls.Add(enterTextBox);
            Controls.Add(regionTextBox);
            Controls.Add(passportTextBox);
            Controls.Add(docNumberTextBox);
            Controls.Add(addressTextBox);
            Controls.Add(placeTextBox);
            Controls.Add(phoneTextBox);
            Controls.Add(middleNameTextBox);
            Controls.Add(firstNameTextBox);
            Controls.Add(lastNameTextBox);
            Controls.Add(insertRowButton);
            Controls.Add(label1);
            Margin = new Padding(6);
            Name = "PersonUserControl";
            Controls.SetChildIndex(label1, 0);
            Controls.SetChildIndex(insertRowButton, 0);
            Controls.SetChildIndex(lastNameTextBox, 0);
            Controls.SetChildIndex(firstNameTextBox, 0);
            Controls.SetChildIndex(middleNameTextBox, 0);
            Controls.SetChildIndex(phoneTextBox, 0);
            Controls.SetChildIndex(placeTextBox, 0);
            Controls.SetChildIndex(addressTextBox, 0);
            Controls.SetChildIndex(docNumberTextBox, 0);
            Controls.SetChildIndex(passportTextBox, 0);
            Controls.SetChildIndex(regionTextBox, 0);
            Controls.SetChildIndex(enterTextBox, 0);
            Controls.SetChildIndex(isbnTextBox, 0);
            Controls.SetChildIndex(commentTextBox, 0);
            Controls.SetChildIndex(birthdayPicker, 0);
            Controls.SetChildIndex(passportDatePicker, 0);
            Controls.SetChildIndex(label4, 0);
            Controls.SetChildIndex(label5, 0);
            Controls.SetChildIndex(addPhotoButton, 0);
            Controls.SetChildIndex(groupComboBox, 0);
            Controls.SetChildIndex(specialtyComboBox, 0);
            Controls.SetChildIndex(label6, 0);
            Controls.SetChildIndex(label7, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button insertRowButton;
        private TextBox lastNameTextBox;
        private TextBox firstNameTextBox;
        private TextBox middleNameTextBox;
        private TextBox phoneTextBox;
        private TextBox placeTextBox;
        private TextBox addressTextBox;
        private TextBox docNumberTextBox;
        private TextBox passportTextBox;
        private TextBox regionTextBox;
        private TextBox enterTextBox;
        private TextBox isbnTextBox;
        private TextBox commentTextBox;
        private DateTimePicker birthdayPicker;
        private DateTimePicker passportDatePicker;
        private Label label4;
        private Label label5;
        private Button addPhotoButton;
        private ComboBox groupComboBox;
        private ComboBox specialtyComboBox;
        private Label label6;
        private Label label7;
    }
}
