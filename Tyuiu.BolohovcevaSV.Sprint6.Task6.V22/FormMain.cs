using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.BolohovcevaSV.Sprint6.Task6.V22.Lib;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task6.V22
{
    public partial class FormMain_BSV : Form
    {
        public FormMain_BSV()
        {
            InitializeComponent();

            buttonOpen_BSV.Click += buttonOpen_BSV_Click;
            buttonDone_BSV.Click += buttonDone_BSV_Click;
            buttonInfo_BSV.Click += buttonInfo_BSV_Click;

            buttonDone_BSV.Enabled = false;
        }
        DataService ds = new DataService();
        string openFilePath;

        private void buttonDone_BSV_Click(object sender, EventArgs e)
        {
            textBoxOut_BSV.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void buttonInfo_BSV_Click(object sender, EventArgs e)
        {
            FormAbout_BSV formAbout = new FormAbout_BSV();
            formAbout.ShowDialog();
        }

        private void buttonOpen_BSV_Click(object sender, EventArgs e)
        {
            openFileDialogTask.ShowDialog();

            if (openFileDialogTask.FileName != "")
            {
                openFilePath = openFileDialogTask.FileName;
                textBoxIn_BSV.Text = File.ReadAllText(openFilePath);
                buttonDone_BSV.Enabled = true;
            }
        }
    }
}
