using Tyuiu.BolohovcevaSV.Sprint6.Task5.V12.Lib;
using System;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task5.V12
{
    public partial class FormMain_BSV : Form
    {
        public FormMain_BSV()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        string path = Path.Combine(@"C:\Users\София\Desktop\DataSprint6","InPutDataFileTask5V12.txt");

        private void buttonDone_BSV_Click(object sender, EventArgs e)
        {
            textBoxResult_BSV.Clear();

            chartFunction_BSV.Series[0].Points.Clear();

            chartFunction_BSV.Series[0].ChartType = SeriesChartType.Line;
            chartFunction_BSV.ChartAreas[0].AxisX.Title = "Х";
            chartFunction_BSV.ChartAreas[0].AxisY.Title = "Y";

            double[] nums = ds.LoadFromDataFile(path);

            for (int i = 0; i < nums.Length; i++)
            {
                textBoxResult_BSV.AppendText(Convert.ToString(nums[i]) + Environment.NewLine);

                chartFunction_BSV.Series[0].Points.AddXY(i + 1, nums[i]);
            }
        }

        private void buttonOpenFile_BSV_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process TXT = new System.Diagnostics.Process();

            TXT.StartInfo.FileName = "Notepad.exe";
            TXT.StartInfo.Arguments = path;
            TXT.Start();
        }

        private void buttonHelp_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнила студентка группы СМАРТб-26-1 Болоховцева София Вячеславовна",
            "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}
