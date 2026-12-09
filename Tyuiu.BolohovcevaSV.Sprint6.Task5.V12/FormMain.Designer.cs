namespace Tyuiu.BolohovcevaSV.Sprint6.Task5.V12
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            tableLayoutPanel1 = new TableLayoutPanel();
            groupBoxCondition_BSV = new GroupBox();
            labelCondition_BSV = new Label();
            panelButtons_BSV = new Panel();
            buttonHelp_BSV = new Button();
            buttonOpenFile_BSV = new Button();
            buttonDone_BSV = new Button();
            groupBoxResult_BSV = new GroupBox();
            textBoxResult_BSV = new TextBox();
            chartFunction_BSV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            tableLayoutPanel1.SuspendLayout();
            groupBoxCondition_BSV.SuspendLayout();
            panelButtons_BSV.SuspendLayout();
            groupBoxResult_BSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_BSV).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(groupBoxCondition_BSV, 0, 0);
            tableLayoutPanel1.Controls.Add(panelButtons_BSV, 1, 0);
            tableLayoutPanel1.Controls.Add(groupBoxResult_BSV, 0, 1);
            tableLayoutPanel1.Controls.Add(chartFunction_BSV, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            tableLayoutPanel1.Size = new Size(874, 713);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBoxCondition_BSV
            // 
            groupBoxCondition_BSV.Controls.Add(labelCondition_BSV);
            groupBoxCondition_BSV.Dock = DockStyle.Fill;
            groupBoxCondition_BSV.Location = new Point(3, 3);
            groupBoxCondition_BSV.Name = "groupBoxCondition_BSV";
            groupBoxCondition_BSV.Size = new Size(431, 136);
            groupBoxCondition_BSV.TabIndex = 0;
            groupBoxCondition_BSV.TabStop = false;
            groupBoxCondition_BSV.Text = "Условие";
            // 
            // labelCondition_BSV
            // 
            labelCondition_BSV.Dock = DockStyle.Fill;
            labelCondition_BSV.Location = new Point(3, 23);
            labelCondition_BSV.Name = "labelCondition_BSV";
            labelCondition_BSV.Size = new Size(425, 110);
            labelCondition_BSV.TabIndex = 0;
            labelCondition_BSV.Text = resources.GetString("labelCondition_BSV.Text");
            // 
            // panelButtons_BSV
            // 
            panelButtons_BSV.Controls.Add(buttonHelp_BSV);
            panelButtons_BSV.Controls.Add(buttonOpenFile_BSV);
            panelButtons_BSV.Controls.Add(buttonDone_BSV);
            panelButtons_BSV.Dock = DockStyle.Fill;
            panelButtons_BSV.Location = new Point(440, 3);
            panelButtons_BSV.Name = "panelButtons_BSV";
            panelButtons_BSV.Size = new Size(431, 136);
            panelButtons_BSV.TabIndex = 1;
            // 
            // buttonHelp_BSV
            // 
            buttonHelp_BSV.Location = new Point(317, 9);
            buttonHelp_BSV.Name = "buttonHelp_BSV";
            buttonHelp_BSV.Size = new Size(107, 124);
            buttonHelp_BSV.TabIndex = 2;
            buttonHelp_BSV.Text = "?";
            buttonHelp_BSV.UseVisualStyleBackColor = true;
            buttonHelp_BSV.Click += buttonHelp_BSV_Click;
            // 
            // buttonOpenFile_BSV
            // 
            buttonOpenFile_BSV.Location = new Point(3, 75);
            buttonOpenFile_BSV.Name = "buttonOpenFile_BSV";
            buttonOpenFile_BSV.Size = new Size(308, 58);
            buttonOpenFile_BSV.TabIndex = 1;
            buttonOpenFile_BSV.Text = "Открыть файл";
            buttonOpenFile_BSV.UseVisualStyleBackColor = true;
            buttonOpenFile_BSV.Click += buttonOpenFile_BSV_Click;
            // 
            // buttonDone_BSV
            // 
            buttonDone_BSV.Location = new Point(3, 9);
            buttonDone_BSV.Name = "buttonDone_BSV";
            buttonDone_BSV.Size = new Size(308, 60);
            buttonDone_BSV.TabIndex = 0;
            buttonDone_BSV.Text = "Выполнить";
            buttonDone_BSV.UseVisualStyleBackColor = true;
            buttonDone_BSV.Click += buttonDone_BSV_Click;
            // 
            // groupBoxResult_BSV
            // 
            groupBoxResult_BSV.Controls.Add(textBoxResult_BSV);
            groupBoxResult_BSV.Dock = DockStyle.Fill;
            groupBoxResult_BSV.Location = new Point(3, 145);
            groupBoxResult_BSV.Name = "groupBoxResult_BSV";
            groupBoxResult_BSV.Size = new Size(431, 565);
            groupBoxResult_BSV.TabIndex = 2;
            groupBoxResult_BSV.TabStop = false;
            groupBoxResult_BSV.Text = "Результат";
            // 
            // textBoxResult_BSV
            // 
            textBoxResult_BSV.Dock = DockStyle.Fill;
            textBoxResult_BSV.Location = new Point(3, 23);
            textBoxResult_BSV.Multiline = true;
            textBoxResult_BSV.Name = "textBoxResult_BSV";
            textBoxResult_BSV.ReadOnly = true;
            textBoxResult_BSV.ScrollBars = ScrollBars.Vertical;
            textBoxResult_BSV.Size = new Size(425, 539);
            textBoxResult_BSV.TabIndex = 0;
            // 
            // chartFunction_BSV
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction_BSV.ChartAreas.Add(chartArea1);
            chartFunction_BSV.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartFunction_BSV.Legends.Add(legend1);
            chartFunction_BSV.Location = new Point(440, 145);
            chartFunction_BSV.Name = "chartFunction_BSV";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_BSV.Series.Add(series1);
            chartFunction_BSV.Size = new Size(431, 565);
            chartFunction_BSV.TabIndex = 3;
            chartFunction_BSV.Text = "chart1";
            // 
            // FormMain_BSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(874, 713);
            Controls.Add(tableLayoutPanel1);
            Name = "FormMain_BSV";
            Text = "Спринт 6 | Таск 5 | Вариант 12 | Болоховцева С. В.";
            tableLayoutPanel1.ResumeLayout(false);
            groupBoxCondition_BSV.ResumeLayout(false);
            panelButtons_BSV.ResumeLayout(false);
            groupBoxResult_BSV.ResumeLayout(false);
            groupBoxResult_BSV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_BSV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private GroupBox groupBoxCondition_BSV;
        private Panel panelButtons_BSV;
        private Button buttonHelp_BSV;
        private Button buttonOpenFile_BSV;
        private Button buttonDone_BSV;
        private GroupBox groupBoxResult_BSV;
        private Label labelCondition_BSV;
        private TextBox textBoxResult_BSV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_BSV;
    }
}
