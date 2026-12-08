using Tyuiu.BolohovcevaSV.Sprint6.Task4.V8.Lib;
using System.IO;
using System.Diagnostics;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task4.V8
{
    public partial class FormMain_BSV : Form
    {
        DataService ds = new DataService();
        public FormMain_BSV()
        {
            InitializeComponent();
        }

        private void buttonDone_BSV_Click(object sender, EventArgs e)
        {
            int startStep = Convert.ToInt32(textBoxStart_BSV.Text);
            int stopStep = Convert.ToInt32(textBoxStop_BSV.Text);

            double[] value = ds.GetMassFunction(startStep, stopStep);

            textBoxResult_BSV.Clear();
            chartFunction_BSV.Series[0].Points.Clear();

            for (int i = 0; i < value.Length; i++)
            {
                textBoxResult_BSV.AppendText(value[i] + Environment.NewLine);
                chartFunction_BSV.Series[0].Points.AddXY(startStep + i, value[i]);
            }
        }

        private void buttonSave_BSV_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), "OutPutFileTask4V8.txt");

            File.WriteAllText(path, textBoxResult_BSV.Text);

            DialogResult dialogResult = MessageBox.Show(
                "Файл " + path + " сохранен успешно!\nОткрыть его в блокноте?",
                "Сообщение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (dialogResult == DialogResult.Yes)
            {
                Process.Start("notepad.exe", path);
            }
        }

        private void buttonHelp_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнила студентка группы СМАРТб-26-1 Болоховцева София Вячеславовна",
            "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
