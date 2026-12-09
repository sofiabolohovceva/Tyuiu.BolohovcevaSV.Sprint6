namespace Tyuiu.BolohovcevaSV.Sprint6.Task7.V24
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain_BSV));
            buttonOpen_BSV = new Button();
            buttonDone_BSV = new Button();
            buttonSave_BSV = new Button();
            buttonInfo_BSV = new Button();
            groupBoxCondition_BSV = new GroupBox();
            textBoxCondition_BSV = new TextBox();
            dataGridViewIn_BSV = new DataGridView();
            dataGridViewOut_BSV = new DataGridView();
            labelIn_BSV = new Label();
            labelOut_BSV = new Label();
            openFileDialogTask_BSV = new OpenFileDialog();
            saveFileDialogTask_BSV = new SaveFileDialog();
            toolTip_BSV = new ToolTip(components);
            groupBoxCondition_BSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_BSV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_BSV).BeginInit();
            SuspendLayout();
            // 
            // buttonOpen_BSV
            // 
            buttonOpen_BSV.Image = (Image)resources.GetObject("buttonOpen_BSV.Image");
            buttonOpen_BSV.Location = new Point(12, 12);
            buttonOpen_BSV.Name = "buttonOpen_BSV";
            buttonOpen_BSV.Size = new Size(64, 67);
            buttonOpen_BSV.TabIndex = 0;
            buttonOpen_BSV.UseVisualStyleBackColor = true;
            // 
            // buttonDone_BSV
            // 
            buttonDone_BSV.Image = (Image)resources.GetObject("buttonDone_BSV.Image");
            buttonDone_BSV.Location = new Point(97, 12);
            buttonDone_BSV.Name = "buttonDone_BSV";
            buttonDone_BSV.Size = new Size(64, 67);
            buttonDone_BSV.TabIndex = 1;
            buttonDone_BSV.UseVisualStyleBackColor = true;
            // 
            // buttonSave_BSV
            // 
            buttonSave_BSV.Image = (Image)resources.GetObject("buttonSave_BSV.Image");
            buttonSave_BSV.Location = new Point(180, 12);
            buttonSave_BSV.Name = "buttonSave_BSV";
            buttonSave_BSV.Size = new Size(79, 67);
            buttonSave_BSV.TabIndex = 2;
            buttonSave_BSV.UseVisualStyleBackColor = true;
            // 
            // buttonInfo_BSV
            // 
            buttonInfo_BSV.Image = (Image)resources.GetObject("buttonInfo_BSV.Image");
            buttonInfo_BSV.Location = new Point(872, 12);
            buttonInfo_BSV.Name = "buttonInfo_BSV";
            buttonInfo_BSV.Size = new Size(79, 67);
            buttonInfo_BSV.TabIndex = 3;
            buttonInfo_BSV.UseVisualStyleBackColor = true;
            // 
            // groupBoxCondition_BSV
            // 
            groupBoxCondition_BSV.Controls.Add(textBoxCondition_BSV);
            groupBoxCondition_BSV.Location = new Point(12, 85);
            groupBoxCondition_BSV.Name = "groupBoxCondition_BSV";
            groupBoxCondition_BSV.Size = new Size(950, 73);
            groupBoxCondition_BSV.TabIndex = 4;
            groupBoxCondition_BSV.TabStop = false;
            groupBoxCondition_BSV.Text = "Условие";
            // 
            // textBoxCondition_BSV
            // 
            textBoxCondition_BSV.Location = new Point(6, 26);
            textBoxCondition_BSV.Multiline = true;
            textBoxCondition_BSV.Name = "textBoxCondition_BSV";
            textBoxCondition_BSV.ReadOnly = true;
            textBoxCondition_BSV.Size = new Size(933, 36);
            textBoxCondition_BSV.TabIndex = 0;
            textBoxCondition_BSV.Text = "Дан файл InPutFileTask7V24.csv, содержащий матрицу целочисленных значений. Заменить чётные элементы второй строки на 1";
            // 
            // dataGridViewIn_BSV
            // 
            dataGridViewIn_BSV.AllowUserToAddRows = false;
            dataGridViewIn_BSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn_BSV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_BSV.Location = new Point(12, 199);
            dataGridViewIn_BSV.Name = "dataGridViewIn_BSV";
            dataGridViewIn_BSV.ReadOnly = true;
            dataGridViewIn_BSV.RowHeadersVisible = false;
            dataGridViewIn_BSV.RowHeadersWidth = 51;
            dataGridViewIn_BSV.Size = new Size(450, 548);
            dataGridViewIn_BSV.TabIndex = 5;
            // 
            // dataGridViewOut_BSV
            // 
            dataGridViewOut_BSV.AllowUserToAddRows = false;
            dataGridViewOut_BSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut_BSV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_BSV.Location = new Point(468, 199);
            dataGridViewOut_BSV.Name = "dataGridViewOut_BSV";
            dataGridViewOut_BSV.ReadOnly = true;
            dataGridViewOut_BSV.RowHeadersVisible = false;
            dataGridViewOut_BSV.RowHeadersWidth = 51;
            dataGridViewOut_BSV.Size = new Size(483, 548);
            dataGridViewOut_BSV.TabIndex = 6;
            // 
            // labelIn_BSV
            // 
            labelIn_BSV.AutoSize = true;
            labelIn_BSV.Location = new Point(12, 168);
            labelIn_BSV.Name = "labelIn_BSV";
            labelIn_BSV.Size = new Size(140, 20);
            labelIn_BSV.TabIndex = 7;
            labelIn_BSV.Text = "Исходная матрица";
            // 
            // labelOut_BSV
            // 
            labelOut_BSV.AutoSize = true;
            labelOut_BSV.Location = new Point(468, 168);
            labelOut_BSV.Name = "labelOut_BSV";
            labelOut_BSV.Size = new Size(75, 20);
            labelOut_BSV.TabIndex = 8;
            labelOut_BSV.Text = "Результат";
            // 
            // openFileDialogTask_BSV
            // 
            openFileDialogTask_BSV.FileName = "openFileDialog1";
            // 
            // FormMain_BSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(963, 759);
            Controls.Add(labelOut_BSV);
            Controls.Add(labelIn_BSV);
            Controls.Add(dataGridViewOut_BSV);
            Controls.Add(dataGridViewIn_BSV);
            Controls.Add(groupBoxCondition_BSV);
            Controls.Add(buttonInfo_BSV);
            Controls.Add(buttonSave_BSV);
            Controls.Add(buttonDone_BSV);
            Controls.Add(buttonOpen_BSV);
            Name = "FormMain_BSV";
            Text = "Спринт 6 | Таск 7 | Вариант 24 | Болоховцева С. В.";
            WindowState = FormWindowState.Maximized;
            groupBoxCondition_BSV.ResumeLayout(false);
            groupBoxCondition_BSV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_BSV).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_BSV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonOpen_BSV;
        private Button buttonDone_BSV;
        private Button buttonSave_BSV;
        private Button buttonInfo_BSV;
        private GroupBox groupBoxCondition_BSV;
        private TextBox textBoxCondition_BSV;
        private DataGridView dataGridViewIn_BSV;
        private DataGridView dataGridViewOut_BSV;
        private Label labelIn_BSV;
        private Label labelOut_BSV;
        private OpenFileDialog openFileDialogTask_BSV;
        private SaveFileDialog saveFileDialogTask_BSV;
        private ToolTip toolTip_BSV;
    }
}
