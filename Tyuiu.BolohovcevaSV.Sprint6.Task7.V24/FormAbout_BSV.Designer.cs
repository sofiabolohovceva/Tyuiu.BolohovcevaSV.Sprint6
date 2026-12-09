namespace Tyuiu.BolohovcevaSV.Sprint6.Task7.V24
{
    partial class FormAbout_BSV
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout_BSV));
            pictureBoxPhoto_BSV = new PictureBox();
            labelName_BSV = new Label();
            labelGroup_BSV = new Label();
            labelTask_BSV = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPhoto_BSV).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxPhoto_BSV
            // 
            pictureBoxPhoto_BSV.Image = (Image)resources.GetObject("pictureBoxPhoto_BSV.Image");
            pictureBoxPhoto_BSV.Location = new Point(12, 12);
            pictureBoxPhoto_BSV.Name = "pictureBoxPhoto_BSV";
            pictureBoxPhoto_BSV.Size = new Size(246, 310);
            pictureBoxPhoto_BSV.TabIndex = 0;
            pictureBoxPhoto_BSV.TabStop = false;
            // 
            // labelName_BSV
            // 
            labelName_BSV.AutoSize = true;
            labelName_BSV.Location = new Point(264, 12);
            labelName_BSV.Name = "labelName_BSV";
            labelName_BSV.Size = new Size(252, 20);
            labelName_BSV.TabIndex = 1;
            labelName_BSV.Text = "Болоховцева София Вячеславовна";
            // 
            // labelGroup_BSV
            // 
            labelGroup_BSV.AutoSize = true;
            labelGroup_BSV.Location = new Point(264, 45);
            labelGroup_BSV.Name = "labelGroup_BSV";
            labelGroup_BSV.Size = new Size(158, 20);
            labelGroup_BSV.TabIndex = 2;
            labelGroup_BSV.Text = "Группа: СМАРТб-26-1";
            // 
            // labelTask_BSV
            // 
            labelTask_BSV.AutoSize = true;
            labelTask_BSV.Location = new Point(264, 75);
            labelTask_BSV.Name = "labelTask_BSV";
            labelTask_BSV.Size = new Size(302, 20);
            labelTask_BSV.TabIndex = 3;
            labelTask_BSV.Text = "Тюменский Индустриальный университет";
            // 
            // FormAbout_BSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 333);
            Controls.Add(labelTask_BSV);
            Controls.Add(labelGroup_BSV);
            Controls.Add(labelName_BSV);
            Controls.Add(pictureBoxPhoto_BSV);
            Name = "FormAbout_BSV";
            Text = "\tО программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxPhoto_BSV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxPhoto_BSV;
        private Label labelName_BSV;
        private Label labelGroup_BSV;
        private Label labelTask_BSV;
    }
}