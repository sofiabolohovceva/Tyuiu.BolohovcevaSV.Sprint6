using Tyuiu.BolohovcevaSV.Sprint6.Task0.V4.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task0.V4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonDone_BSV_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();

            try
            {
                textBoxResult_BSV.Text = Convert.ToString(
                    ds.Calculate(Convert.ToInt32(textBoxVarA_BSV.Text))
                );
            }
            catch
            {
                MessageBox.Show(
                    "Введены неверные данные",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void buttonHelp_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
            "Таск 0 выполнила студентка группы СМАРТб-26-1 Болоховцева София Вячеславовна",
            "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void textBoxVarA_BSV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != 8))
            {
                e.Handled = true;
            }
        }
    }
}
