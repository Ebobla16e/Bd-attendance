namespace pgSQL
{
    partial class InfoForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InfoForm));
            pictureBox = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // pictureBox
            // 
            pictureBox.Image = (Image)resources.GetObject("pictureBox.Image");
            pictureBox.Location = new Point(12, 12);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(283, 283);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.TabIndex = 11;
            pictureBox.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Corbel", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(346, 265);
            label1.Name = "label1";
            label1.Size = new Size(256, 24);
            label1.TabIndex = 12;
            label1.Text = "Кибирев Валерий Олегович";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Corbel", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label2.Location = new Point(318, 214);
            label2.Name = "label2";
            label2.Size = new Size(155, 28);
            label2.TabIndex = 13;
            label2.Text = "Разработчик:";
            // 
            // label3
            // 
            label3.Font = new Font("Corbel", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.Location = new Point(318, 12);
            label3.Name = "label3";
            label3.Size = new Size(446, 128);
            label3.TabIndex = 14;
            label3.Text = "Прикладное программное обеспечение деятельности деканата университета";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Corbel", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(346, 244);
            label4.Name = "label4";
            label4.Size = new Size(202, 21);
            label4.TabIndex = 15;
            label4.Text = "студент группы БО221ИСТ";
            // 
            // InfoForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 306);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox);
            Name = "InfoForm";
            Text = "InfoForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}