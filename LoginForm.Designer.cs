namespace pgSQL
{
    partial class LoginForm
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
            label1 = new Label();
            label2 = new Label();
            loginTextBox = new TextBox();
            passwordTextBox = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            signInButton = new Button();
            pictureBox = new PictureBox();
            lastNameTextBox = new TextBox();
            firstNameTextBox = new TextBox();
            middleNameTextBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Corbel", 13.8F, FontStyle.Bold);
            label1.Location = new Point(12, 22);
            label1.Name = "label1";
            label1.Size = new Size(75, 28);
            label1.TabIndex = 0;
            label1.Text = "Логин";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Corbel", 13.8F, FontStyle.Bold);
            label2.Location = new Point(12, 100);
            label2.Name = "label2";
            label2.Size = new Size(90, 28);
            label2.TabIndex = 2;
            label2.Text = "Пароль";
            // 
            // loginTextBox
            // 
            loginTextBox.BorderStyle = BorderStyle.None;
            loginTextBox.Font = new Font("Corbel", 12F);
            loginTextBox.Location = new Point(23, 53);
            loginTextBox.Name = "loginTextBox";
            loginTextBox.Size = new Size(181, 25);
            loginTextBox.TabIndex = 4;
            loginTextBox.Leave += loginTextBox_Leave;
            // 
            // passwordTextBox
            // 
            passwordTextBox.BorderStyle = BorderStyle.None;
            passwordTextBox.Font = new Font("Corbel", 12F);
            passwordTextBox.Location = new Point(23, 131);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(181, 25);
            passwordTextBox.TabIndex = 5;
            passwordTextBox.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.Font = new Font("Corbel", 10.2F);
            label3.Location = new Point(12, 362);
            label3.Name = "label3";
            label3.Size = new Size(88, 23);
            label3.TabIndex = 6;
            label3.Text = "Подсказка";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Corbel", 10.2F);
            label4.ForeColor = SystemColors.AppWorkspace;
            label4.Location = new Point(12, 395);
            label4.Name = "label4";
            label4.Size = new Size(54, 21);
            label4.TabIndex = 7;
            label4.Text = "admin";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Corbel", 10.2F);
            label5.ForeColor = SystemColors.AppWorkspace;
            label5.Location = new Point(12, 416);
            label5.Name = "label5";
            label5.Size = new Size(54, 21);
            label5.TabIndex = 8;
            label5.Text = "admin";
            // 
            // signInButton
            // 
            signInButton.BackColor = Color.MediumAquamarine;
            signInButton.Font = new Font("Corbel", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 204);
            signInButton.Location = new Point(12, 188);
            signInButton.Name = "signInButton";
            signInButton.Size = new Size(192, 78);
            signInButton.TabIndex = 9;
            signInButton.Text = "Войти";
            signInButton.UseVisualStyleBackColor = false;
            signInButton.Click += signInButton_Click;
            // 
            // pictureBox
            // 
            pictureBox.Location = new Point(299, 33);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(202, 244);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.TabIndex = 10;
            pictureBox.TabStop = false;
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.BackColor = SystemColors.Control;
            lastNameTextBox.BorderStyle = BorderStyle.None;
            lastNameTextBox.Font = new Font("Corbel", 12F);
            lastNameTextBox.Location = new Point(297, 302);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(203, 25);
            lastNameTextBox.TabIndex = 11;
            lastNameTextBox.TextAlign = HorizontalAlignment.Right;
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.BackColor = SystemColors.Control;
            firstNameTextBox.BorderStyle = BorderStyle.None;
            firstNameTextBox.Font = new Font("Corbel", 12F);
            firstNameTextBox.Location = new Point(297, 342);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(203, 25);
            firstNameTextBox.TabIndex = 12;
            firstNameTextBox.TextAlign = HorizontalAlignment.Right;
            // 
            // middleNameTextBox
            // 
            middleNameTextBox.BackColor = SystemColors.Control;
            middleNameTextBox.BorderStyle = BorderStyle.None;
            middleNameTextBox.Font = new Font("Corbel", 12F);
            middleNameTextBox.Location = new Point(297, 380);
            middleNameTextBox.Name = "middleNameTextBox";
            middleNameTextBox.Size = new Size(203, 25);
            middleNameTextBox.TabIndex = 13;
            middleNameTextBox.TextAlign = HorizontalAlignment.Right;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(539, 450);
            Controls.Add(middleNameTextBox);
            Controls.Add(firstNameTextBox);
            Controls.Add(lastNameTextBox);
            Controls.Add(pictureBox);
            Controls.Add(signInButton);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(passwordTextBox);
            Controls.Add(loginTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "LoginForm";
            Text = "Вход в систему";
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox loginTextBox;
        private TextBox passwordTextBox;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button signInButton;
        private PictureBox pictureBox;
        private TextBox lastNameTextBox;
        private TextBox firstNameTextBox;
        private TextBox middleNameTextBox;
    }
}