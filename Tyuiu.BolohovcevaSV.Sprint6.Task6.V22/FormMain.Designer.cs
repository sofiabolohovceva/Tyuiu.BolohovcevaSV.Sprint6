namespace Tyuiu.BolohovcevaSV.Sprint6.Task6.V22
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
            panelTop_BSV = new Panel();
            buttonInfo_BSV = new Button();
            buttonDone_BSV = new Button();
            buttonOpen_BSV = new Button();
            textBoxCondition_BSV = new GroupBox();
            textBoxTask_BSV = new TextBox();
            panelData_BSV = new Panel();
            panelOut_BSV = new Panel();
            textBoxOut_BSV = new TextBox();
            labelOut_BSV = new Label();
            panelIn_BSV = new Panel();
            textBoxIn_BSV = new TextBox();
            labelIn_BSV = new Label();
            openFileDialogTask = new OpenFileDialog();
            panelTop_BSV.SuspendLayout();
            textBoxCondition_BSV.SuspendLayout();
            panelData_BSV.SuspendLayout();
            panelOut_BSV.SuspendLayout();
            panelIn_BSV.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop_BSV
            // 
            panelTop_BSV.Controls.Add(buttonInfo_BSV);
            panelTop_BSV.Controls.Add(buttonDone_BSV);
            panelTop_BSV.Controls.Add(buttonOpen_BSV);
            panelTop_BSV.Dock = DockStyle.Top;
            panelTop_BSV.Location = new Point(0, 0);
            panelTop_BSV.Name = "panelTop_BSV";
            panelTop_BSV.Size = new Size(789, 201);
            panelTop_BSV.TabIndex = 0;
            // 
            // buttonInfo_BSV
            // 
            buttonInfo_BSV.Image = (Image)resources.GetObject("buttonInfo_BSV.Image");
            buttonInfo_BSV.Location = new Point(706, 12);
            buttonInfo_BSV.Name = "buttonInfo_BSV";
            buttonInfo_BSV.Size = new Size(82, 65);
            buttonInfo_BSV.TabIndex = 2;
            buttonInfo_BSV.Text = "?";
            buttonInfo_BSV.UseVisualStyleBackColor = true;
            // 
            // buttonDone_BSV
            // 
            buttonDone_BSV.Image = (Image)resources.GetObject("buttonDone_BSV.Image");
            buttonDone_BSV.Location = new Point(95, 12);
            buttonDone_BSV.Name = "buttonDone_BSV";
            buttonDone_BSV.Size = new Size(84, 65);
            buttonDone_BSV.TabIndex = 1;
            buttonDone_BSV.Text = "Выполнить";
            buttonDone_BSV.UseVisualStyleBackColor = true;
            // 
            // buttonOpen_BSV
            // 
            buttonOpen_BSV.Image = (Image)resources.GetObject("buttonOpen_BSV.Image");
            buttonOpen_BSV.Location = new Point(12, 12);
            buttonOpen_BSV.Name = "buttonOpen_BSV";
            buttonOpen_BSV.Size = new Size(77, 65);
            buttonOpen_BSV.TabIndex = 0;
            buttonOpen_BSV.Text = "Открыть";
            buttonOpen_BSV.UseVisualStyleBackColor = true;
            // 
            // textBoxCondition_BSV
            // 
            textBoxCondition_BSV.Controls.Add(textBoxTask_BSV);
            textBoxCondition_BSV.Location = new Point(0, 97);
            textBoxCondition_BSV.Name = "textBoxCondition_BSV";
            textBoxCondition_BSV.Size = new Size(800, 104);
            textBoxCondition_BSV.TabIndex = 1;
            textBoxCondition_BSV.TabStop = false;
            textBoxCondition_BSV.Text = "Условие";
            // 
            // textBoxTask_BSV
            // 
            textBoxTask_BSV.Location = new Point(9, 22);
            textBoxTask_BSV.Multiline = true;
            textBoxTask_BSV.Name = "textBoxTask_BSV";
            textBoxTask_BSV.ReadOnly = true;
            textBoxTask_BSV.Size = new Size(785, 76);
            textBoxTask_BSV.TabIndex = 0;
            textBoxTask_BSV.Text = resources.GetString("textBoxTask_BSV.Text");
            // 
            // panelData_BSV
            // 
            panelData_BSV.Controls.Add(panelOut_BSV);
            panelData_BSV.Controls.Add(panelIn_BSV);
            panelData_BSV.Dock = DockStyle.Fill;
            panelData_BSV.Location = new Point(0, 201);
            panelData_BSV.Name = "panelData_BSV";
            panelData_BSV.Size = new Size(789, 433);
            panelData_BSV.TabIndex = 2;
            // 
            // panelOut_BSV
            // 
            panelOut_BSV.Controls.Add(textBoxOut_BSV);
            panelOut_BSV.Controls.Add(labelOut_BSV);
            panelOut_BSV.Dock = DockStyle.Fill;
            panelOut_BSV.Location = new Point(392, 0);
            panelOut_BSV.Name = "panelOut_BSV";
            panelOut_BSV.Size = new Size(397, 433);
            panelOut_BSV.TabIndex = 1;
            // 
            // textBoxOut_BSV
            // 
            textBoxOut_BSV.Location = new Point(3, 33);
            textBoxOut_BSV.Multiline = true;
            textBoxOut_BSV.Name = "textBoxOut_BSV";
            textBoxOut_BSV.Size = new Size(385, 393);
            textBoxOut_BSV.TabIndex = 1;
            // 
            // labelOut_BSV
            // 
            labelOut_BSV.AutoSize = true;
            labelOut_BSV.Location = new Point(3, 10);
            labelOut_BSV.Name = "labelOut_BSV";
            labelOut_BSV.Size = new Size(57, 20);
            labelOut_BSV.TabIndex = 0;
            labelOut_BSV.Text = "Вывод:";
            // 
            // panelIn_BSV
            // 
            panelIn_BSV.Controls.Add(textBoxIn_BSV);
            panelIn_BSV.Controls.Add(labelIn_BSV);
            panelIn_BSV.Dock = DockStyle.Left;
            panelIn_BSV.Location = new Point(0, 0);
            panelIn_BSV.Name = "panelIn_BSV";
            panelIn_BSV.Size = new Size(392, 433);
            panelIn_BSV.TabIndex = 0;
            // 
            // textBoxIn_BSV
            // 
            textBoxIn_BSV.Location = new Point(6, 33);
            textBoxIn_BSV.Multiline = true;
            textBoxIn_BSV.Name = "textBoxIn_BSV";
            textBoxIn_BSV.ReadOnly = true;
            textBoxIn_BSV.Size = new Size(372, 397);
            textBoxIn_BSV.TabIndex = 1;
            // 
            // labelIn_BSV
            // 
            labelIn_BSV.AutoSize = true;
            labelIn_BSV.Location = new Point(6, 10);
            labelIn_BSV.Name = "labelIn_BSV";
            labelIn_BSV.Size = new Size(46, 20);
            labelIn_BSV.TabIndex = 0;
            labelIn_BSV.Text = "Ввод:";
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.FileName = "openFileDialogTask";
            // 
            // FormMain_BSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(789, 634);
            Controls.Add(textBoxCondition_BSV);
            Controls.Add(panelData_BSV);
            Controls.Add(panelTop_BSV);
            Name = "FormMain_BSV";
            Text = "Спринт 6 | Таск 6 | Вариант 22 | Болоховцева С. В.";
            panelTop_BSV.ResumeLayout(false);
            textBoxCondition_BSV.ResumeLayout(false);
            textBoxCondition_BSV.PerformLayout();
            panelData_BSV.ResumeLayout(false);
            panelOut_BSV.ResumeLayout(false);
            panelOut_BSV.PerformLayout();
            panelIn_BSV.ResumeLayout(false);
            panelIn_BSV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop_BSV;
        private Button buttonInfo_BSV;
        private Button buttonDone_BSV;
        private Button buttonOpen_BSV;
        private GroupBox textBoxCondition_BSV;
        private TextBox textBoxTask_BSV;
        private Panel panelData_BSV;
        private Panel panelOut_BSV;
        private TextBox textBoxOut_BSV;
        private Label labelOut_BSV;
        private Panel panelIn_BSV;
        private TextBox textBoxIn_BSV;
        private Label labelIn_BSV;
        private OpenFileDialog openFileDialogTask;
    }
}
