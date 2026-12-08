using System;
using System.Windows.Forms;
using Tyuiu.BolohovcevaSV.Sprint6.Task2.V5.Lib;


namespace Tyuiu.BolohovtsevaSV.Sprint6.Task2.V5
{
    public partial class FormMain_BSV : Form
    {
        public FormMain_BSV()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        private void buttonDone_BSV_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_BSV.Text);
                int stopStep = Convert.ToInt32(textBoxStop_BSV.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);

                this.chartFunction_BSV.Titles.Add("График функции F(x)");
                this.chartFunction_BSV.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartFunction_BSV.ChartAreas[0].AxisY.Title = "Ось Y";

                for (int i = 0; i < len; i++)
                {
                    this.dataGridViewFunction_BSV.Rows.Add(
                        Convert.ToString(startStep),
                        Convert.ToString(valueArray[i]));

                    this.chartFunction_BSV.Series[0].Points.AddXY(startStep, valueArray[i]);

                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Проверьте правильность введённых данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнила студентка группы СМАРТб-26-1 Болоховцева София Вячеславовна",
            "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
