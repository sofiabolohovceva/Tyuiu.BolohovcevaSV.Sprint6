using System;
using System.Windows.Forms;
using Tyuiu.BolohovcevaSV.Sprint6.Task1.V18.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task1.V18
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
                int startStep = Convert.ToInt32(textBoxStartStep_BSV.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_BSV.Text);

                string strLine;
                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray = new double[len];
                valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_BSV.Text = "";
                textBoxResult_BSV.AppendText("+-----------+-------------+" + Environment.NewLine);
                textBoxResult_BSV.AppendText("|     X     |     f(x)    |" + Environment.NewLine);
                textBoxResult_BSV.AppendText("+-----------+-------------+" + Environment.NewLine);

                for (int i = 0; i <= len - 1; i++)
                {
                    strLine = String.Format("|{0,5:d}    | {1, 5:f2}    |", startStep, valueArray[i]);
                    textBoxResult_BSV.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введите корректные данные");
            }
        }

        private void buttonHelp_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнила студентка группы СМАРТб-26-1 Болоховцева София Вячеславовна",
            "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
