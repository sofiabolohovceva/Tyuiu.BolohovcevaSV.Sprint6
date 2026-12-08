namespace Tyuiu.BolohovcevaSV.Sprint6.Task4.V8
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
            groupBoxCondition_BSV = new GroupBox();
            labelCondition_BSV = new Label();
            chartFunction_BSV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            tableLayoutPanelMain_BSV = new TableLayoutPanel();
            textBoxResult_BSV = new TextBox();
            flowLayoutPanelButtons_BSV = new FlowLayoutPanel();
            buttonDone_BSV = new Button();
            buttonSave_BSV = new Button();
            buttonHelp_BSV = new Button();
            groupBoxSettings_BSV = new GroupBox();
            textBoxStop_BSV = new TextBox();
            labelStop_BSV = new Label();
            textBoxStart_BSV = new TextBox();
            labelStart_BSV = new Label();
            groupBoxCondition_BSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_BSV).BeginInit();
            tableLayoutPanelMain_BSV.SuspendLayout();
            flowLayoutPanelButtons_BSV.SuspendLayout();
            groupBoxSettings_BSV.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_BSV
            // 
            groupBoxCondition_BSV.Controls.Add(labelCondition_BSV);
            groupBoxCondition_BSV.Dock = DockStyle.Fill;
            groupBoxCondition_BSV.Location = new Point(3, 3);
            groupBoxCondition_BSV.Name = "groupBoxCondition_BSV";
            groupBoxCondition_BSV.Size = new Size(477, 124);
            groupBoxCondition_BSV.TabIndex = 0;
            groupBoxCondition_BSV.TabStop = false;
            groupBoxCondition_BSV.Text = "Условие";
            // 
            // labelCondition_BSV
            // 
            labelCondition_BSV.Location = new Point(10, 23);
            labelCondition_BSV.Name = "labelCondition_BSV";
            labelCondition_BSV.Size = new Size(475, 84);
            labelCondition_BSV.TabIndex = 0;
            labelCondition_BSV.Text = resources.GetString("labelCondition_BSV.Text");
            // 
            // chartFunction_BSV
            // 
            chartArea1.AxisX.Title = "X";
            chartArea1.AxisY.Title = "F(X)";
            chartArea1.Name = "ChartArea1";
            chartFunction_BSV.ChartAreas.Add(chartArea1);
            chartFunction_BSV.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartFunction_BSV.Legends.Add(legend1);
            chartFunction_BSV.Location = new Point(486, 133);
            chartFunction_BSV.Name = "chartFunction_BSV";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_BSV.Series.Add(series1);
            chartFunction_BSV.Size = new Size(719, 465);
            chartFunction_BSV.TabIndex = 2;
            chartFunction_BSV.Text = "chart1";
            // 
            // tableLayoutPanelMain_BSV
            // 
            tableLayoutPanelMain_BSV.ColumnCount = 2;
            tableLayoutPanelMain_BSV.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanelMain_BSV.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanelMain_BSV.Controls.Add(chartFunction_BSV, 1, 1);
            tableLayoutPanelMain_BSV.Controls.Add(groupBoxCondition_BSV, 0, 0);
            tableLayoutPanelMain_BSV.Controls.Add(textBoxResult_BSV, 0, 1);
            tableLayoutPanelMain_BSV.Controls.Add(flowLayoutPanelButtons_BSV, 0, 2);
            tableLayoutPanelMain_BSV.Controls.Add(groupBoxSettings_BSV, 1, 0);
            tableLayoutPanelMain_BSV.Dock = DockStyle.Fill;
            tableLayoutPanelMain_BSV.Location = new Point(0, 0);
            tableLayoutPanelMain_BSV.Name = "tableLayoutPanelMain_BSV";
            tableLayoutPanelMain_BSV.RowCount = 3;
            tableLayoutPanelMain_BSV.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
            tableLayoutPanelMain_BSV.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain_BSV.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            tableLayoutPanelMain_BSV.Size = new Size(1208, 656);
            tableLayoutPanelMain_BSV.TabIndex = 3;
            // 
            // textBoxResult_BSV
            // 
            textBoxResult_BSV.Dock = DockStyle.Fill;
            textBoxResult_BSV.Location = new Point(3, 133);
            textBoxResult_BSV.Multiline = true;
            textBoxResult_BSV.Name = "textBoxResult_BSV";
            textBoxResult_BSV.ReadOnly = true;
            textBoxResult_BSV.Size = new Size(477, 465);
            textBoxResult_BSV.TabIndex = 2;
            textBoxResult_BSV.Text = "Результат";
            // 
            // flowLayoutPanelButtons_BSV
            // 
            tableLayoutPanelMain_BSV.SetColumnSpan(flowLayoutPanelButtons_BSV, 2);
            flowLayoutPanelButtons_BSV.Controls.Add(buttonDone_BSV);
            flowLayoutPanelButtons_BSV.Controls.Add(buttonSave_BSV);
            flowLayoutPanelButtons_BSV.Controls.Add(buttonHelp_BSV);
            flowLayoutPanelButtons_BSV.Location = new Point(3, 604);
            flowLayoutPanelButtons_BSV.Name = "flowLayoutPanelButtons_BSV";
            flowLayoutPanelButtons_BSV.Size = new Size(477, 49);
            flowLayoutPanelButtons_BSV.TabIndex = 4;
            flowLayoutPanelButtons_BSV.WrapContents = false;
            // 
            // buttonDone_BSV
            // 
            buttonDone_BSV.Location = new Point(3, 3);
            buttonDone_BSV.Name = "buttonDone_BSV";
            buttonDone_BSV.Size = new Size(178, 40);
            buttonDone_BSV.TabIndex = 3;
            buttonDone_BSV.Text = "Выполнить";
            buttonDone_BSV.UseVisualStyleBackColor = true;
            buttonDone_BSV.Click += buttonDone_BSV_Click;
            // 
            // buttonSave_BSV
            // 
            buttonSave_BSV.Location = new Point(187, 3);
            buttonSave_BSV.Name = "buttonSave_BSV";
            buttonSave_BSV.Size = new Size(169, 40);
            buttonSave_BSV.TabIndex = 5;
            buttonSave_BSV.Text = "Сохранить";
            buttonSave_BSV.UseVisualStyleBackColor = true;
            buttonSave_BSV.Click += buttonSave_BSV_Click;
            // 
            // buttonHelp_BSV
            // 
            buttonHelp_BSV.Location = new Point(362, 3);
            buttonHelp_BSV.Name = "buttonHelp_BSV";
            buttonHelp_BSV.Size = new Size(106, 40);
            buttonHelp_BSV.TabIndex = 6;
            buttonHelp_BSV.Text = "Справка";
            buttonHelp_BSV.UseVisualStyleBackColor = true;
            buttonHelp_BSV.Click += buttonHelp_BSV_Click;
            // 
            // groupBoxSettings_BSV
            // 
            groupBoxSettings_BSV.Controls.Add(textBoxStop_BSV);
            groupBoxSettings_BSV.Controls.Add(labelStop_BSV);
            groupBoxSettings_BSV.Controls.Add(textBoxStart_BSV);
            groupBoxSettings_BSV.Controls.Add(labelStart_BSV);
            groupBoxSettings_BSV.Dock = DockStyle.Fill;
            groupBoxSettings_BSV.Location = new Point(486, 3);
            groupBoxSettings_BSV.Name = "groupBoxSettings_BSV";
            groupBoxSettings_BSV.Size = new Size(719, 124);
            groupBoxSettings_BSV.TabIndex = 5;
            groupBoxSettings_BSV.TabStop = false;
            groupBoxSettings_BSV.Text = "Параметры функции";
            // 
            // textBoxStop_BSV
            // 
            textBoxStop_BSV.Location = new Point(201, 59);
            textBoxStop_BSV.Name = "textBoxStop_BSV";
            textBoxStop_BSV.Size = new Size(125, 27);
            textBoxStop_BSV.TabIndex = 3;
            // 
            // labelStop_BSV
            // 
            labelStop_BSV.AutoSize = true;
            labelStop_BSV.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelStop_BSV.Location = new Point(201, 33);
            labelStop_BSV.Name = "labelStop_BSV";
            labelStop_BSV.Size = new Size(52, 23);
            labelStop_BSV.TabIndex = 2;
            labelStop_BSV.Text = "Стоп:";
            // 
            // textBoxStart_BSV
            // 
            textBoxStart_BSV.Location = new Point(8, 59);
            textBoxStart_BSV.Name = "textBoxStart_BSV";
            textBoxStart_BSV.Size = new Size(125, 27);
            textBoxStart_BSV.TabIndex = 1;
            // 
            // labelStart_BSV
            // 
            labelStart_BSV.AutoSize = true;
            labelStart_BSV.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelStart_BSV.Location = new Point(8, 33);
            labelStart_BSV.Name = "labelStart_BSV";
            labelStart_BSV.Size = new Size(58, 23);
            labelStart_BSV.TabIndex = 0;
            labelStart_BSV.Text = "Старт:";
            // 
            // FormMain_BSV
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1208, 656);
            Controls.Add(tableLayoutPanelMain_BSV);
            Name = "FormMain_BSV";
            Text = "Спринт 6 | Таск 4 | Вариант 8 | Болоховцева С. В.";
            groupBoxCondition_BSV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartFunction_BSV).EndInit();
            tableLayoutPanelMain_BSV.ResumeLayout(false);
            tableLayoutPanelMain_BSV.PerformLayout();
            flowLayoutPanelButtons_BSV.ResumeLayout(false);
            groupBoxSettings_BSV.ResumeLayout(false);
            groupBoxSettings_BSV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_BSV;
        private Label labelCondition_BSV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_BSV;
        private TableLayoutPanel tableLayoutPanelMain_BSV;
        private TextBox textBoxResult_BSV;
        private Button buttonDone_BSV;
        private FlowLayoutPanel flowLayoutPanelButtons_BSV;
        private Button buttonSave_BSV;
        private Button buttonHelp_BSV;
        private GroupBox groupBoxSettings_BSV;
        private TextBox textBoxStart_BSV;
        private Label labelStart_BSV;
        private TextBox textBoxStop_BSV;
        private Label labelStop_BSV;
    }
}
