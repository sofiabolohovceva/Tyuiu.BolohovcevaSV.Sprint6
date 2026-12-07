namespace Tyuiu.BolohovcevaSV.Sprint6.Task0.V4
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            groupBoxCondition_BSV = new GroupBox();
            pictureBoxFormula_BSV = new PictureBox();
            labelCondition_BSV = new Label();
            groupBoxInput_BSV = new GroupBox();
            textBoxVarA_BSV = new TextBox();
            labelVarA_BSV = new Label();
            groupBoxOutput_BSV = new GroupBox();
            textBoxResult_BSV = new TextBox();
            labelResult_BSV = new Label();
            buttonHelp_BSV = new Button();
            buttonDone_BSV = new Button();
            groupBoxCondition_BSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_BSV).BeginInit();
            groupBoxInput_BSV.SuspendLayout();
            groupBoxOutput_BSV.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_BSV
            // 
            groupBoxCondition_BSV.Controls.Add(pictureBoxFormula_BSV);
            groupBoxCondition_BSV.Controls.Add(labelCondition_BSV);
            groupBoxCondition_BSV.Location = new Point(12, 12);
            groupBoxCondition_BSV.Name = "groupBoxCondition_BSV";
            groupBoxCondition_BSV.Size = new Size(498, 148);
            groupBoxCondition_BSV.TabIndex = 0;
            groupBoxCondition_BSV.TabStop = false;
            groupBoxCondition_BSV.Text = "Условие";
            // 
            // pictureBoxFormula_BSV
            // 
            pictureBoxFormula_BSV.Image = (Image)resources.GetObject("pictureBoxFormula_BSV.Image");
            pictureBoxFormula_BSV.Location = new Point(6, 57);
            pictureBoxFormula_BSV.Name = "pictureBoxFormula_BSV";
            pictureBoxFormula_BSV.Size = new Size(430, 62);
            pictureBoxFormula_BSV.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFormula_BSV.TabIndex = 1;
            pictureBoxFormula_BSV.TabStop = false;
            // 
            // labelCondition_BSV
            // 
            labelCondition_BSV.AutoSize = true;
            labelCondition_BSV.Location = new Point(6, 23);
            labelCondition_BSV.Name = "labelCondition_BSV";
            labelCondition_BSV.Size = new Size(257, 20);
            labelCondition_BSV.TabIndex = 0;
            labelCondition_BSV.Text = "Вычислить выражение по формуле";
            // 
            // groupBoxInput_BSV
            // 
            groupBoxInput_BSV.Controls.Add(textBoxVarA_BSV);
            groupBoxInput_BSV.Controls.Add(labelVarA_BSV);
            groupBoxInput_BSV.Location = new Point(12, 166);
            groupBoxInput_BSV.Name = "groupBoxInput_BSV";
            groupBoxInput_BSV.Size = new Size(228, 125);
            groupBoxInput_BSV.TabIndex = 1;
            groupBoxInput_BSV.TabStop = false;
            groupBoxInput_BSV.Text = "Ввод данных";
            // 
            // textBoxVarA_BSV
            // 
            textBoxVarA_BSV.Location = new Point(6, 56);
            textBoxVarA_BSV.Name = "textBoxVarA_BSV";
            textBoxVarA_BSV.Size = new Size(125, 27);
            textBoxVarA_BSV.TabIndex = 1;
            textBoxVarA_BSV.KeyPress += textBoxVarA_BSV_KeyPress;
            // 
            // labelVarA_BSV
            // 
            labelVarA_BSV.AutoSize = true;
            labelVarA_BSV.Location = new Point(6, 33);
            labelVarA_BSV.Name = "labelVarA_BSV";
            labelVarA_BSV.Size = new Size(111, 20);
            labelVarA_BSV.TabIndex = 0;
            labelVarA_BSV.Text = "Переменная X";
            // 
            // groupBoxOutput_BSV
            // 
            groupBoxOutput_BSV.Controls.Add(textBoxResult_BSV);
            groupBoxOutput_BSV.Controls.Add(labelResult_BSV);
            groupBoxOutput_BSV.Location = new Point(260, 166);
            groupBoxOutput_BSV.Name = "groupBoxOutput_BSV";
            groupBoxOutput_BSV.Size = new Size(250, 125);
            groupBoxOutput_BSV.TabIndex = 2;
            groupBoxOutput_BSV.TabStop = false;
            groupBoxOutput_BSV.Text = "Вывод данных";
            // 
            // textBoxResult_BSV
            // 
            textBoxResult_BSV.Location = new Point(6, 56);
            textBoxResult_BSV.Name = "textBoxResult_BSV";
            textBoxResult_BSV.ReadOnly = true;
            textBoxResult_BSV.Size = new Size(125, 27);
            textBoxResult_BSV.TabIndex = 1;
            // 
            // labelResult_BSV
            // 
            labelResult_BSV.AutoSize = true;
            labelResult_BSV.Location = new Point(6, 33);
            labelResult_BSV.Name = "labelResult_BSV";
            labelResult_BSV.Size = new Size(75, 20);
            labelResult_BSV.TabIndex = 0;
            labelResult_BSV.Text = "Результат";
            // 
            // buttonHelp_BSV
            // 
            buttonHelp_BSV.Location = new Point(260, 297);
            buttonHelp_BSV.Name = "buttonHelp_BSV";
            buttonHelp_BSV.Size = new Size(47, 42);
            buttonHelp_BSV.TabIndex = 3;
            buttonHelp_BSV.Text = "?";
            buttonHelp_BSV.UseVisualStyleBackColor = true;
            buttonHelp_BSV.Click += buttonHelp_BSV_Click;
            // 
            // buttonDone_BSV
            // 
            buttonDone_BSV.Location = new Point(313, 297);
            buttonDone_BSV.Name = "buttonDone_BSV";
            buttonDone_BSV.Size = new Size(197, 42);
            buttonDone_BSV.TabIndex = 4;
            buttonDone_BSV.Text = "Выполнить";
            buttonDone_BSV.UseVisualStyleBackColor = true;
            buttonDone_BSV.Click += buttonDone_BSV_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 351);
            Controls.Add(buttonDone_BSV);
            Controls.Add(buttonHelp_BSV);
            Controls.Add(groupBoxOutput_BSV);
            Controls.Add(groupBoxInput_BSV);
            Controls.Add(groupBoxCondition_BSV);
            Name = "Form1";
            Text = "\tСпринт 6 | Таск 0 | Вариант 4 | Болоховцева С. В.";
            groupBoxCondition_BSV.ResumeLayout(false);
            groupBoxCondition_BSV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_BSV).EndInit();
            groupBoxInput_BSV.ResumeLayout(false);
            groupBoxInput_BSV.PerformLayout();
            groupBoxOutput_BSV.ResumeLayout(false);
            groupBoxOutput_BSV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_BSV;
        private GroupBox groupBoxInput_BSV;
        private GroupBox groupBoxOutput_BSV;
        private PictureBox pictureBoxFormula_BSV;
        private Label labelCondition_BSV;
        private TextBox textBoxVarA_BSV;
        private Label labelVarA_BSV;
        private TextBox textBoxResult_BSV;
        private Label labelResult_BSV;
        private Button buttonHelp_BSV;
        private Button buttonDone_BSV;
    }
}
