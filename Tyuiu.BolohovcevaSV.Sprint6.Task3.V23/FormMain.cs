using System;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Tyuiu.BolohovcevaSV.Sprint6.Task3.V23.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task3.V23
{
    public partial class FormMain_BSV : Form
    {
        public FormMain_BSV()
        {
            InitializeComponent();
            this.Load += FormMain_BSV_Load;
        }

        private void FormMain_BSV_Load(object sender, EventArgs e)
        {
            int[,] matrix = {{ 0, -19, 25, 34, 0 },
                             { -19, -16, 1, -5, 34 },
                             { 1, 13, -5, -17, -5 },
                             { 3, -9, -15, -1, 0 },
                             { 1, 20, 15, -5, 31 }};

            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;

            dataGridViewInput_BSV.ColumnCount = columns;
            dataGridViewInput_BSV.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewInput_BSV.Columns[i].Width = 40;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewInput_BSV.Rows[i].Cells[j].Value =
                        Convert.ToString(matrix[i, j]);
                }
            }
        }

        private void buttonDone_BSV_Click(object sender, EventArgs e)
        {
            int[,] matrix =
    {
        { 0, -19, 25, 34, 0 },
        { -19, -16, 1, -5, 34 },
        { 1, 13, -5, -17, -5 },
        { 3, -9, -15, -1, 0 },
        { 1, 20, 15, -5, 31 }
    };

            DataService ds = new DataService();
            int[,] result = ds.Calculate(matrix);

            int rows = result.GetUpperBound(0) + 1;
            int columns = result.Length / rows;

            dataGridViewResult_BSV.ColumnCount = columns;
            dataGridViewResult_BSV.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewResult_BSV.Columns[i].Width = 40;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewResult_BSV.Rows[i].Cells[j].Value =
                        Convert.ToString(result[i, j]);
                }
            }
        }

        private void buttonHelp_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнила студентка группы СМАРТб-26-1 Болоховцева София Вячеславовна",
            "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
