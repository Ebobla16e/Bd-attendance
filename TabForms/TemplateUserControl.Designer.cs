namespace pgSQL.TabForms
{
    public partial class TemplateUserControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TemplateUserControl));
            panel1 = new Panel();
            wordReportButton = new Button();
            excelReportButton = new Button();
            label3 = new Label();
            deleteRowButton = new Button();
            label2 = new Label();
            label1 = new Label();
            updateButton = new Button();
            saveButton = new Button();
            userControlLabel = new Label();
            toggleViewButton = new Button();
            closeButton = new Button();
            dataGridView = new DataGridView();
            richTextBox = new RichTextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.MediumAquamarine;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(wordReportButton);
            panel1.Controls.Add(excelReportButton);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(deleteRowButton);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(updateButton);
            panel1.Controls.Add(saveButton);
            panel1.Controls.Add(userControlLabel);
            panel1.Controls.Add(toggleViewButton);
            panel1.Controls.Add(closeButton);
            panel1.Dock = DockStyle.Top;
            panel1.Font = new Font("Segoe UI", 12F);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1298, 51);
            panel1.TabIndex = 0;
            // 
            // wordReportButton
            // 
            wordReportButton.BackgroundImage = (Image)resources.GetObject("wordReportButton.BackgroundImage");
            wordReportButton.BackgroundImageLayout = ImageLayout.Zoom;
            wordReportButton.Font = new Font("Segoe UI", 8F);
            wordReportButton.Location = new Point(1056, 2);
            wordReportButton.Margin = new Padding(4);
            wordReportButton.Name = "wordReportButton";
            wordReportButton.Size = new Size(45, 45);
            wordReportButton.TabIndex = 10;
            wordReportButton.UseVisualStyleBackColor = true;
            wordReportButton.Click += wordReportButton_Click;
            // 
            // excelReportButton
            // 
            excelReportButton.BackgroundImage = (Image)resources.GetObject("excelReportButton.BackgroundImage");
            excelReportButton.BackgroundImageLayout = ImageLayout.Zoom;
            excelReportButton.Font = new Font("Segoe UI", 8F);
            excelReportButton.Location = new Point(1104, 2);
            excelReportButton.Margin = new Padding(4);
            excelReportButton.Name = "excelReportButton";
            excelReportButton.Size = new Size(45, 45);
            excelReportButton.TabIndex = 9;
            excelReportButton.UseVisualStyleBackColor = true;
            excelReportButton.Click += excelReportButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Corbel", 9F);
            label3.Location = new Point(785, 17);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(108, 18);
            label3.TabIndex = 8;
            label3.Text = "Удалить строку";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // deleteRowButton
            // 
            deleteRowButton.BackgroundImage = (Image)resources.GetObject("deleteRowButton.BackgroundImage");
            deleteRowButton.BackgroundImageLayout = ImageLayout.Zoom;
            deleteRowButton.Font = new Font("Segoe UI", 8F);
            deleteRowButton.Location = new Point(894, 8);
            deleteRowButton.Margin = new Padding(4);
            deleteRowButton.Name = "deleteRowButton";
            deleteRowButton.Size = new Size(35, 35);
            deleteRowButton.TabIndex = 7;
            deleteRowButton.UseVisualStyleBackColor = true;
            deleteRowButton.Click += deleteRowButton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Corbel", 9F);
            label2.Location = new Point(448, 7);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(129, 18);
            label2.TabIndex = 6;
            label2.Text = "Сохранить данные";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Corbel", 9F);
            label1.Location = new Point(244, 7);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(124, 18);
            label1.TabIndex = 5;
            label1.Text = "Обновить данные";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // updateButton
            // 
            updateButton.BackgroundImage = (Image)resources.GetObject("updateButton.BackgroundImage");
            updateButton.BackgroundImageLayout = ImageLayout.Zoom;
            updateButton.Font = new Font("Segoe UI", 8F);
            updateButton.Location = new Point(369, 3);
            updateButton.Margin = new Padding(4);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(45, 45);
            updateButton.TabIndex = 4;
            updateButton.UseVisualStyleBackColor = true;
            updateButton.Click += updateButton_Click;
            // 
            // saveButton
            // 
            saveButton.BackgroundImage = (Image)resources.GetObject("saveButton.BackgroundImage");
            saveButton.BackgroundImageLayout = ImageLayout.Zoom;
            saveButton.Font = new Font("Segoe UI", 8F);
            saveButton.Location = new Point(575, 3);
            saveButton.Margin = new Padding(4);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(45, 45);
            saveButton.TabIndex = 3;
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // userControlLabel
            // 
            userControlLabel.AutoSize = true;
            userControlLabel.Font = new Font("Corbel", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            userControlLabel.Location = new Point(10, 7);
            userControlLabel.Margin = new Padding(4, 0, 4, 0);
            userControlLabel.Name = "userControlLabel";
            userControlLabel.Size = new Size(223, 35);
            userControlLabel.TabIndex = 3;
            userControlLabel.Text = "Название формы";
            userControlLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // toggleViewButton
            // 
            toggleViewButton.BackgroundImage = (Image)resources.GetObject("toggleViewButton.BackgroundImage");
            toggleViewButton.BackgroundImageLayout = ImageLayout.Zoom;
            toggleViewButton.Font = new Font("Segoe UI", 8F);
            toggleViewButton.Location = new Point(1185, 2);
            toggleViewButton.Margin = new Padding(4);
            toggleViewButton.Name = "toggleViewButton";
            toggleViewButton.Size = new Size(45, 45);
            toggleViewButton.TabIndex = 2;
            toggleViewButton.UseVisualStyleBackColor = true;
            toggleViewButton.Click += toggleViewButton_Click;
            // 
            // closeButton
            // 
            closeButton.BackgroundImage = (Image)resources.GetObject("closeButton.BackgroundImage");
            closeButton.BackgroundImageLayout = ImageLayout.Zoom;
            closeButton.Font = new Font("Segoe UI", 8F);
            closeButton.Location = new Point(1247, 2);
            closeButton.Margin = new Padding(4);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(45, 45);
            closeButton.TabIndex = 1;
            closeButton.UseVisualStyleBackColor = true;
            closeButton.Click += closeButton_Click;
            // 
            // dataGridView
            // 
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(3, 58);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(931, 530);
            dataGridView.TabIndex = 1;
            // 
            // richTextBox
            // 
            richTextBox.Font = new Font("Corbel", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            richTextBox.Location = new Point(3, 594);
            richTextBox.Name = "richTextBox";
            richTextBox.Size = new Size(931, 101);
            richTextBox.TabIndex = 2;
            richTextBox.Text = "";
            // 
            // TemplateUserControl
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(richTextBox);
            Controls.Add(dataGridView);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "TemplateUserControl";
            Size = new Size(1298, 698);
            Load += TemplateUserControl_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button closeButton;
        private Button toggleViewButton;
        public Label userControlLabel;
        public DataGridView dataGridView;
        public Button updateButton;
        public Button saveButton;
        public Label label1;
        public Label label2;
        private RichTextBox richTextBox;
        public Label label3;
        public Button deleteRowButton;
        private Button wordReportButton;
        private Button excelReportButton;
    }
}
