using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.WindowsAPICodePack.Dialogs;
using static FileUtilitiesCommon.FileManagement;
using static FileUtilitiesCommon.HexConverter;

namespace FileUtilitiesWinforms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            functionComboBox.SelectedIndex = 0;
            offsetComboBox.Visible = false;
            offsetComboBox.SelectedIndex = 0;
            offsetLabel.Visible = false;
            customOffsetTextBox.Visible = false;
            customOffsetLabel.Visible = false;
#if DEBUG
            dryrunCheckBox.Visible = true;
#endif
        }

        private void functionComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (functionComboBox.SelectedIndex == 2)
            {
                offsetComboBox.Visible = true;
                offsetLabel.Visible = true;
                if (offsetComboBox.SelectedIndex == 5)
                {
                    customOffsetTextBox.Visible = true;
                    customOffsetLabel.Visible = true;
                }
                else
                {
                    customOffsetTextBox.Visible = false;
                    customOffsetLabel.Visible = false;
                }
            }
            else
            {
                offsetComboBox.Visible = false;
                offsetLabel.Visible = false;
                customOffsetTextBox.Visible = false;
                customOffsetLabel.Visible = false;
            }
        }

        private void offsetComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (offsetComboBox.SelectedIndex == 5)
            {
                customOffsetTextBox.Visible = true;
                customOffsetLabel.Visible = true;
            }
            else
            {
                customOffsetTextBox.Visible = false;
                customOffsetLabel.Visible = false;
            }
        }

        private void runButton_Click(object sender, EventArgs e)
        {
            // Get from fileDialogs
            string sourcePath = sourcePathTextBox.Text;
            string outPath = outPathTextBox.Text;

            // Get from dropdown when using hex converter
            int offset;

            bool dryrun = dryrunCheckBox.Checked;

            int functionState = functionComboBox.SelectedIndex;
            switch (functionState)
            {
                // Copy
                case 0:
                    Copy(sourcePath, outPath, dryrun);
#if DEBUG
                    Debug.WriteLine($"You called copy on {sourcePath} to {outPath}");
#endif
                    break;

                // Move
                case 1:
                    MoveFiles(sourcePath, outPath, dryrun);
#if DEBUG
                    Debug.WriteLine($"You called move on {sourcePath} to {outPath}");
#endif
                    break;

                // Dec->Hex
                case 2:
                    offset = GetOffset();
                    ConvertFile(sourcePath, outPath, offset, dryrun);
#if DEBUG
                    Debug.WriteLine($"You called dec->hex on {sourcePath} to {outPath}");
#endif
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
            sourcePathDialog.IsFolderPicker = true;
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
        private int GetOffset()
        {
            switch (offsetComboBox.SelectedIndex)
            {
                // No Offset
                case 0:
                    return 0;

                // Weapon
                case 1:
                    return 0x00000000;

                // Armor
                case 2:
                    return 0x10000000;

                // Accessories
                case 3:
                    return 0x20000000;

                // Goods
                case 4:
                    return 0x40000000;

                // Custom
                case 5:
                    int offset;
                    if (int.TryParse(customOffsetTextBox.Text, out offset))
                    {
                        return offset;
                    }
                    throw new Exception("No custom offset provided");

                default:
                    return 0;
            }
        }

        private void dryrunCheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
