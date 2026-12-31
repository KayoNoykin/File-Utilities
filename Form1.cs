using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.WindowsAPICodePack.Dialogs;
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // when selected index changes, change the UI a bit? - new form?
        }

        private void runButton_Click(object sender, EventArgs e)
        {
            // Get from fileDialogs
            string sourcePath = sourcePathTextBox.Text;
            string outPath = outPathTextBox.Text;

            // Get from dropdown when using hex converter
            int offset = 0;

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

                default:
                    MessageBox.Show("Please select a function");
                    break;
            }
        }

        private void sourcePathDialogButton_Click(object sender, EventArgs e)
        {
            CommonOpenFileDialog sourcePathDialog = new CommonOpenFileDialog();
            sourcePathDialog.InitialDirectory = "C:\\Users";
            if (sourcePathDialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                sourcePathTextBox.Text = sourcePathDialog.FileName;
            }
        }

        private void outPathDialogButton_Click(object sender, EventArgs e)
        {
            CommonOpenFileDialog outPathDialog = new CommonOpenFileDialog();
            outPathDialog.InitialDirectory = "C:\\Users";
            outPathDialog.IsFolderPicker = true;
            if (outPathDialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                outPathTextBox.Text = outPathDialog.FileName;
            }
        }
    }
}
