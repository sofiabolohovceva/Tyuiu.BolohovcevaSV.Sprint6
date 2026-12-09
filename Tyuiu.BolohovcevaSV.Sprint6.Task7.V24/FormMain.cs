
using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.BolohovcevaSV.Sprint6.Task7.V24.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task7.V24
{
    public partial class FormMain_BSV : Form
    {
        public FormMain_BSV()
        {
            InitializeComponent();

            toolTip_BSV.SetToolTip(buttonOpen_BSV, "Открыть файл с матрицей");
            toolTip_BSV.SetToolTip(buttonDone_BSV, "Выполнить обработку матрицы");
            toolTip_BSV.SetToolTip(buttonSave_BSV, "Сохранить результат в файл");
            toolTip_BSV.SetToolTip(buttonInfo_BSV, "Информация о программе");

            openFileDialogTask_BSV.Filter = "CSV files|*.csv";
            saveFileDialogTask_BSV.Filter = "CSV files|*.csv";

            buttonOpen_BSV.Click += buttonOpen_BSV_Click;
            buttonDone_BSV.Click += buttonDone_BSV_Click;
            buttonSave_BSV.Click += buttonSave_BSV_Click;
            buttonInfo_BSV.Click += buttonInfo_BSV_Click;
        }

        string path;

        private void buttonOpen_BSV_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_BSV.ShowDialog() == DialogResult.OK)
            {
                path = openFileDialogTask_BSV.FileName;

                string[] lines = File.ReadAllLines(path);

                dataGridViewIn_BSV.Rows.Clear();
                dataGridViewIn_BSV.Columns.Clear();

                string[] numbers = lines[0].Split(',', ';');

                for (int j = 0; j < numbers.Length; j++)
                {
                    dataGridViewIn_BSV.Columns.Add("Column" + j, (j + 1).ToString());
                }

                for (int i = 0; i < lines.Length; i++)
                {
                    string[] row = lines[i].Split(',', ';');
                    dataGridViewIn_BSV.Rows.Add(row);
                }
            }
        }

        private void buttonDone_BSV_Click(object sender, EventArgs e)
        {
            if (path == null)
            {
                MessageBox.Show("Сначала откройте файл!");
                return;
            }

            DataService ds = new DataService();

            int[,] matrix = ds.GetMatrix(path);

            dataGridViewOut_BSV.Rows.Clear();
            dataGridViewOut_BSV.Columns.Clear();

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                dataGridViewOut_BSV.Columns.Add("Column" + j, (j + 1).ToString());
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                string[] row = new string[matrix.GetLength(1)];

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    row[j] = matrix[i, j].ToString();
                }

                dataGridViewOut_BSV.Rows.Add(row);
            }
        }

        private void buttonSave_BSV_Click(object sender, EventArgs e)
        {
            if (dataGridViewOut_BSV.Rows.Count == 0)
            {
                MessageBox.Show("Сначала выполните обработку!");
                return;
            }

            if (saveFileDialogTask_BSV.ShowDialog() == DialogResult.OK)
            {
                string[] lines = new string[dataGridViewOut_BSV.Rows.Count];

                for (int i = 0; i < dataGridViewOut_BSV.Rows.Count; i++)
                {
                    string line = "";

                    for (int j = 0; j < dataGridViewOut_BSV.Columns.Count; j++)
                    {
                        line += dataGridViewOut_BSV.Rows[i].Cells[j].Value.ToString();

                        if (j < dataGridViewOut_BSV.Columns.Count - 1)
                        {
                            line += ";";
                        }
                    }

                    lines[i] = line;
                }

                File.WriteAllLines(saveFileDialogTask_BSV.FileName, lines);

                MessageBox.Show("Файл сохранён!");
            }
        }

        private void buttonInfo_BSV_Click(object sender, EventArgs e)
        {
            FormAbout_BSV about = new FormAbout_BSV();
            about.ShowDialog();
        }
    }
}
