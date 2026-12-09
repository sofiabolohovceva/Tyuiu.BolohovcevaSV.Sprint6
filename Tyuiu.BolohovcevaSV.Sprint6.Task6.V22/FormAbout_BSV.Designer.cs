namespace Tyuiu.BolohovcevaSV.Sprint6.Task6.V22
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
            pictureBox_BSV = new PictureBox();
            labelName_BSV = new Label();
            labelGroup_BSV = new Label();
            labelInfo_BSV = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox_BSV).BeginInit();
            SuspendLayout();
            // 
            // pictureBox_BSV
            // 
            pictureBox_BSV.Image = (Image)resources.GetObject("pictureBox_BSV.Image");
            pictureBox_BSV.Location = new Point(12, 12);
            pictureBox_BSV.Name = "pictureBox_BSV";
            pictureBox_BSV.Size = new Size(199, 273);
            pictureBox_BSV.TabIndex = 0;
            pictureBox_BSV.TabStop = false;
            // 
            // labelName_BSV
            // 
            labelName_BSV.Location = new Point(222, 13);
            labelName_BSV.Name = "labelName_BSV";
            labelName_BSV.Size = new Size(341, 25);
            labelName_BSV.TabIndex = 1;
            labelName_BSV.Text = "Болоховцева София Вячеславовна";
            // 
            // labelGroup_BSV
            // 
            labelGroup_BSV.Location = new Point(222, 38);
            labelGroup_BSV.Name = "labelGroup_BSV";
            labelGroup_BSV.Size = new Size(341, 25);
            labelGroup_BSV.TabIndex = 2;
            labelGroup_BSV.Text = "СМАРТб-26-1";
            // 
            // labelInfo_BSV
            // 
            labelInfo_BSV.Location = new Point(222, 63);
            labelInfo_BSV.Name = "labelInfo_BSV";
            labelInfo_BSV.Size = new Size(341, 25);
            labelInfo_BSV.TabIndex = 3;
            labelInfo_BSV.Text = "Тюменский Индустриальный университет";
            // 
            // FormAbout_BSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(575, 297);
            Controls.Add(labelInfo_BSV);
            Controls.Add(labelGroup_BSV);
            Controls.Add(labelName_BSV);
            Controls.Add(pictureBox_BSV);
            Name = "FormAbout_BSV";
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBox_BSV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox_BSV;
        private Label labelName_BSV;
        private Label labelGroup_BSV;
        private Label labelInfo_BSV;
    }
}