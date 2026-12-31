using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static File_Utilities.FileManagement;
using static File_Utilities.HexConverter;

namespace File_Utilities
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void sourcePathDialog_HelpRequest(object sender, EventArgs e)
        {

        }

        private void outPathDialog_HelpRequest(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // when selected index changes, change the UI a bit? - new form?
        }

        private void runButton_Click(object sender, EventArgs e)
        {
            // Get from fileDialogs
            string sourcePath;
            string outPath;

            // Get from dropdown when using hex converter
            int offset;

            int functionState = comboBox1.SelectedIndex;
            switch (functionState)
            {
                // Copy
                case 0:
                    Copy(sourcePath, outPath);
                    break;

                // Move
                case 1:
                    MoveFiles(sourcePath, outPath);
                    break;

                // Dec->Hex
                case 2:
                    ConvertFile(sourcePath, outPath, offset);
                    break;
            }
        }
    }
}
