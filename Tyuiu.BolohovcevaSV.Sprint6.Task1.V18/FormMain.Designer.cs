namespace Tyuiu.BolohovcevaSV.Sprint6.Task1.V18
{
    partial class FormMain_BSV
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain_BSV));
            groupBoxCondition_BSV = new GroupBox();
            pictureBoxFormula_BSV = new PictureBox();
            labelCondition_BSV = new Label();
            groupBoxInput_BSV = new GroupBox();
            textBoxStopStep_BSV = new TextBox();
            labelStopStep_BSV = new Label();
            textBoxStartStep_BSV = new TextBox();
            labelStartStep_BSV = new Label();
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
            groupBoxCondition_BSV.Size = new Size(478, 251);
            groupBoxCondition_BSV.TabIndex = 0;
            groupBoxCondition_BSV.TabStop = false;
            groupBoxCondition_BSV.Text = "Условие";
            // 
            // pictureBoxFormula_BSV
            // 
            pictureBoxFormula_BSV.Image = (Image)resources.GetObject("pictureBoxFormula_BSV.Image");
            pictureBoxFormula_BSV.Location = new Point(6, 86);
            pictureBoxFormula_BSV.Name = "pictureBoxFormula_BSV";
            pictureBoxFormula_BSV.Size = new Size(345, 49);
            pictureBoxFormula_BSV.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFormula_BSV.TabIndex = 1;
            pictureBoxFormula_BSV.TabStop = false;
            // 
            // labelCondition_BSV
            // 
            labelCondition_BSV.Location = new Point(6, 33);
            labelCondition_BSV.Name = "labelCondition_BSV";
            labelCondition_BSV.Size = new Size(409, 50);
            labelCondition_BSV.TabIndex = 0;
            labelCondition_BSV.Text = "Вычислить значения функции на заданном диапазоне от -5 до 5 с шагом 1. Результат округлить до двух знаков после запятой.";
            // 
            // groupBoxInput_BSV
            // 
            groupBoxInput_BSV.Controls.Add(textBoxStopStep_BSV);
            groupBoxInput_BSV.Controls.Add(labelStopStep_BSV);
            groupBoxInput_BSV.Controls.Add(textBoxStartStep_BSV);
            groupBoxInput_BSV.Controls.Add(labelStartStep_BSV);
            groupBoxInput_BSV.Location = new Point(12, 269);
            groupBoxInput_BSV.Name = "groupBoxInput_BSV";
            groupBoxInput_BSV.Size = new Size(478, 108);
            groupBoxInput_BSV.TabIndex = 1;
            groupBoxInput_BSV.TabStop = false;
            groupBoxInput_BSV.Text = "Ввод данных";
            // 
            // textBoxStopStep_BSV
            // 
            textBoxStopStep_BSV.Location = new Point(215, 55);
            textBoxStopStep_BSV.Name = "textBoxStopStep_BSV";
            textBoxStopStep_BSV.Size = new Size(125, 27);
            textBoxStopStep_BSV.TabIndex = 3;
            // 
            // labelStopStep_BSV
            // 
            labelStopStep_BSV.AutoSize = true;
            labelStopStep_BSV.Location = new Point(215, 32);
            labelStopStep_BSV.Name = "labelStopStep_BSV";
            labelStopStep_BSV.Size = new Size(151, 20);
            labelStopStep_BSV.TabIndex = 2;
            labelStopStep_BSV.Text = "Конечное значение:";
            // 
            // textBoxStartStep_BSV
            // 
            textBoxStartStep_BSV.Location = new Point(6, 55);
            textBoxStartStep_BSV.Name = "textBoxStartStep_BSV";
            textBoxStartStep_BSV.Size = new Size(125, 27);
            textBoxStartStep_BSV.TabIndex = 1;
            // 
            // labelStartStep_BSV
            // 
            labelStartStep_BSV.AutoSize = true;
            labelStartStep_BSV.Location = new Point(6, 32);
            labelStartStep_BSV.Name = "labelStartStep_BSV";
            labelStartStep_BSV.Size = new Size(159, 20);
            labelStartStep_BSV.TabIndex = 0;
            labelStartStep_BSV.Text = "Начальное значение:";
            // 
            // groupBoxOutput_BSV
            // 
            groupBoxOutput_BSV.Controls.Add(textBoxResult_BSV);
            groupBoxOutput_BSV.Controls.Add(labelResult_BSV);
            groupBoxOutput_BSV.Location = new Point(509, 12);
            groupBoxOutput_BSV.Name = "groupBoxOutput_BSV";
            groupBoxOutput_BSV.Size = new Size(316, 426);
            groupBoxOutput_BSV.TabIndex = 2;
            groupBoxOutput_BSV.TabStop = false;
            groupBoxOutput_BSV.Text = "Вывод данных";
            // 
            // textBoxResult_BSV
            // 
            textBoxResult_BSV.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult_BSV.Location = new Point(6, 56);
            textBoxResult_BSV.Multiline = true;
            textBoxResult_BSV.Name = "textBoxResult_BSV";
            textBoxResult_BSV.ReadOnly = true;
            textBoxResult_BSV.ScrollBars = ScrollBars.Vertical;
            textBoxResult_BSV.Size = new Size(304, 364);
            textBoxResult_BSV.TabIndex = 1;
            textBoxResult_BSV.WordWrap = false;
            // 
            // labelResult_BSV
            // 
            labelResult_BSV.AutoSize = true;
            labelResult_BSV.Location = new Point(6, 33);
            labelResult_BSV.Name = "labelResult_BSV";
            labelResult_BSV.Size = new Size(78, 20);
            labelResult_BSV.TabIndex = 0;
            labelResult_BSV.Text = "Результат:";
            // 
            // buttonHelp_BSV
            // 
            buttonHelp_BSV.BackColor = Color.FromArgb(192, 255, 255);
            buttonHelp_BSV.Location = new Point(12, 383);
            buttonHelp_BSV.Name = "buttonHelp_BSV";
            buttonHelp_BSV.Size = new Size(165, 55);
            buttonHelp_BSV.TabIndex = 3;
            buttonHelp_BSV.Text = "Справка";
            buttonHelp_BSV.UseVisualStyleBackColor = false;
            buttonHelp_BSV.Click += buttonHelp_BSV_Click;
            // 
            // buttonDone_BSV
            // 
            buttonDone_BSV.BackColor = Color.FromArgb(192, 255, 192);
            buttonDone_BSV.FlatStyle = FlatStyle.Flat;
            buttonDone_BSV.Location = new Point(183, 383);
            buttonDone_BSV.Name = "buttonDone_BSV";
            buttonDone_BSV.Size = new Size(307, 55);
            buttonDone_BSV.TabIndex = 4;
            buttonDone_BSV.Text = "Выполнить";
            buttonDone_BSV.UseVisualStyleBackColor = false;
            buttonDone_BSV.Click += buttonDone_BSV_Click;
            // 
            // FormMain_BSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(837, 450);
            Controls.Add(buttonDone_BSV);
            Controls.Add(buttonHelp_BSV);
            Controls.Add(groupBoxOutput_BSV);
            Controls.Add(groupBoxInput_BSV);
            Controls.Add(groupBoxCondition_BSV);
            Name = "FormMain_BSV";
            Text = "Спринт 6 | Таск 1 | Вариант 18 | Болоховцева С. В.";
            groupBoxCondition_BSV.ResumeLayout(false);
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
        private Label labelCondition_BSV;
        private PictureBox pictureBoxFormula_BSV;
        private Label labelStartStep_BSV;
        private TextBox textBoxStopStep_BSV;
        private Label labelStopStep_BSV;
        private TextBox textBoxStartStep_BSV;
        private TextBox textBoxResult_BSV;
        private Label labelResult_BSV;
        private Button buttonHelp_BSV;
        private Button buttonDone_BSV;
    }
}
