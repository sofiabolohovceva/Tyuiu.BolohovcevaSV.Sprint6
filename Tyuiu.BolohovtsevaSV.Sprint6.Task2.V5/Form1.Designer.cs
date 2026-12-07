namespace Tyuiu.BolohovtsevaSV.Sprint6.Task2.V5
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain_BSV));
            groupBoxCondition_BSV = new GroupBox();
            labelCondition_BSV = new Label();
            groupBoxInput_BSV = new GroupBox();
            textBoxStop_BSV = new TextBox();
            labelStop_BSV = new Label();
            textBoxStart_BSV = new TextBox();
            labelStart_BSV = new Label();
            buttonHelp_BSV = new Button();
            buttonDone_BSV = new Button();
            groupBoxOutput_BSV = new GroupBox();
            chartFunction_BSV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridViewFunction_BSV = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            pictureBox1 = new PictureBox();
            groupBoxCondition_BSV.SuspendLayout();
            groupBoxInput_BSV.SuspendLayout();
            groupBoxOutput_BSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_BSV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_BSV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_BSV
            // 
            groupBoxCondition_BSV.Controls.Add(pictureBox1);
            groupBoxCondition_BSV.Controls.Add(labelCondition_BSV);
            groupBoxCondition_BSV.Location = new Point(12, 12);
            groupBoxCondition_BSV.Name = "groupBoxCondition_BSV";
            groupBoxCondition_BSV.Size = new Size(618, 291);
            groupBoxCondition_BSV.TabIndex = 0;
            groupBoxCondition_BSV.TabStop = false;
            groupBoxCondition_BSV.Text = "Условие";
            // 
            // labelCondition_BSV
            // 
            labelCondition_BSV.Location = new Point(6, 32);
            labelCondition_BSV.Name = "labelCondition_BSV";
            labelCondition_BSV.Size = new Size(364, 67);
            labelCondition_BSV.TabIndex = 0;
            labelCondition_BSV.Text = "Протабулировать функцию на отрезке [-5; 5] с шагом 1. При делении на ноль вывести 0. Результат округлить до 2 знаков после запятой.";
            // 
            // groupBoxInput_BSV
            // 
            groupBoxInput_BSV.Controls.Add(textBoxStop_BSV);
            groupBoxInput_BSV.Controls.Add(labelStop_BSV);
            groupBoxInput_BSV.Controls.Add(textBoxStart_BSV);
            groupBoxInput_BSV.Controls.Add(labelStart_BSV);
            groupBoxInput_BSV.Location = new Point(12, 309);
            groupBoxInput_BSV.Name = "groupBoxInput_BSV";
            groupBoxInput_BSV.Size = new Size(227, 100);
            groupBoxInput_BSV.TabIndex = 1;
            groupBoxInput_BSV.TabStop = false;
            groupBoxInput_BSV.Text = "Ввод данных";
            // 
            // textBoxStop_BSV
            // 
            textBoxStop_BSV.Location = new Point(115, 55);
            textBoxStop_BSV.Name = "textBoxStop_BSV";
            textBoxStop_BSV.Size = new Size(94, 27);
            textBoxStop_BSV.TabIndex = 3;
            // 
            // labelStop_BSV
            // 
            labelStop_BSV.AutoSize = true;
            labelStop_BSV.Location = new Point(115, 32);
            labelStop_BSV.Name = "labelStop_BSV";
            labelStop_BSV.Size = new Size(94, 20);
            labelStop_BSV.TabIndex = 2;
            labelStop_BSV.Text = "Конец шага:";
            // 
            // textBoxStart_BSV
            // 
            textBoxStart_BSV.Location = new Point(6, 55);
            textBoxStart_BSV.Name = "textBoxStart_BSV";
            textBoxStart_BSV.Size = new Size(88, 27);
            textBoxStart_BSV.TabIndex = 1;
            // 
            // labelStart_BSV
            // 
            labelStart_BSV.AutoSize = true;
            labelStart_BSV.Location = new Point(6, 32);
            labelStart_BSV.Name = "labelStart_BSV";
            labelStart_BSV.Size = new Size(88, 20);
            labelStart_BSV.TabIndex = 0;
            labelStart_BSV.Text = "Старт шага:";
            // 
            // buttonHelp_BSV
            // 
            buttonHelp_BSV.BackColor = SystemColors.GradientActiveCaption;
            buttonHelp_BSV.FlatAppearance.MouseDownBackColor = SystemColors.ActiveCaption;
            buttonHelp_BSV.FlatAppearance.MouseOverBackColor = Color.Fuchsia;
            buttonHelp_BSV.FlatStyle = FlatStyle.Flat;
            buttonHelp_BSV.ForeColor = Color.Black;
            buttonHelp_BSV.Location = new Point(248, 318);
            buttonHelp_BSV.Name = "buttonHelp_BSV";
            buttonHelp_BSV.Size = new Size(134, 91);
            buttonHelp_BSV.TabIndex = 2;
            buttonHelp_BSV.Text = "Справка";
            buttonHelp_BSV.UseVisualStyleBackColor = false;
            buttonHelp_BSV.Click += buttonHelp_BSV_Click;
            // 
            // buttonDone_BSV
            // 
            buttonDone_BSV.BackColor = Color.FromArgb(192, 255, 255);
            buttonDone_BSV.FlatAppearance.MouseDownBackColor = Color.FromArgb(192, 255, 255);
            buttonDone_BSV.FlatAppearance.MouseOverBackColor = Color.FromArgb(128, 255, 128);
            buttonDone_BSV.FlatStyle = FlatStyle.Flat;
            buttonDone_BSV.Location = new Point(388, 318);
            buttonDone_BSV.Name = "buttonDone_BSV";
            buttonDone_BSV.Size = new Size(242, 91);
            buttonDone_BSV.TabIndex = 3;
            buttonDone_BSV.Text = "Выполнить";
            buttonDone_BSV.UseVisualStyleBackColor = false;
            buttonDone_BSV.Click += buttonDone_BSV_Click;
            // 
            // groupBoxOutput_BSV
            // 
            groupBoxOutput_BSV.Controls.Add(chartFunction_BSV);
            groupBoxOutput_BSV.Controls.Add(dataGridViewFunction_BSV);
            groupBoxOutput_BSV.Location = new Point(636, 12);
            groupBoxOutput_BSV.Name = "groupBoxOutput_BSV";
            groupBoxOutput_BSV.Size = new Size(937, 397);
            groupBoxOutput_BSV.TabIndex = 4;
            groupBoxOutput_BSV.TabStop = false;
            groupBoxOutput_BSV.Text = "Вывод данных";
            // 
            // chartFunction_BSV
            // 
            chartArea1.AxisX.Title = "X";
            chartArea1.AxisY.Title = "F(X)";
            chartArea1.Name = "ChartArea1";
            chartFunction_BSV.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction_BSV.Legends.Add(legend1);
            chartFunction_BSV.Location = new Point(314, 32);
            chartFunction_BSV.Name = "chartFunction_BSV";
            series1.BorderWidth = 2;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Color = Color.FromArgb(0, 0, 64);
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_BSV.Series.Add(series1);
            chartFunction_BSV.Size = new Size(617, 365);
            chartFunction_BSV.TabIndex = 1;
            chartFunction_BSV.Text = "chart1";
            title1.Name = "Title1";
            title1.Text = "График функции F(X)";
            chartFunction_BSV.Titles.Add(title1);
            // 
            // dataGridViewFunction_BSV
            // 
            dataGridViewFunction_BSV.AllowUserToAddRows = false;
            dataGridViewFunction_BSV.AllowUserToDeleteRows = false;
            dataGridViewFunction_BSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewFunction_BSV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_BSV.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            dataGridViewFunction_BSV.Location = new Point(6, 32);
            dataGridViewFunction_BSV.Name = "dataGridViewFunction_BSV";
            dataGridViewFunction_BSV.ReadOnly = true;
            dataGridViewFunction_BSV.RowHeadersWidth = 51;
            dataGridViewFunction_BSV.Size = new Size(302, 365);
            dataGridViewFunction_BSV.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "X";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "F(X)";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(6, 102);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(261, 44);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // FormMain_BSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1585, 453);
            Controls.Add(groupBoxOutput_BSV);
            Controls.Add(buttonDone_BSV);
            Controls.Add(buttonHelp_BSV);
            Controls.Add(groupBoxInput_BSV);
            Controls.Add(groupBoxCondition_BSV);
            Name = "FormMain_BSV";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 2 | Вариант 5 | Болоховцева С. В.";
            groupBoxCondition_BSV.ResumeLayout(false);
            groupBoxInput_BSV.ResumeLayout(false);
            groupBoxInput_BSV.PerformLayout();
            groupBoxOutput_BSV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartFunction_BSV).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_BSV).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_BSV;
        private Label labelCondition_BSV;
        private GroupBox groupBoxInput_BSV;
        private Label labelStart_BSV;
        private TextBox textBoxStop_BSV;
        private Label labelStop_BSV;
        private TextBox textBoxStart_BSV;
        private Button buttonHelp_BSV;
        private Button buttonDone_BSV;
        private GroupBox groupBoxOutput_BSV;
        private DataGridView dataGridViewFunction_BSV;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_BSV;
        private PictureBox pictureBox1;
    }
}
