namespace File_Utilities
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            sourcePathDialog = new FolderBrowserDialog();
            outPathDialog = new FolderBrowserDialog();
            comboBox1 = new ComboBox();
            runButton = new Button();
            SuspendLayout();
            // 
            // sourcePathDialog
            // 
            sourcePathDialog.HelpRequest += sourcePathDialog_HelpRequest;
            // 
            // outPathDialog
            // 
            outPathDialog.HelpRequest += outPathDialog_HelpRequest;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Copy Files", "Move Files", "Convert Decimal to Hexadecimal" });
            comboBox1.Location = new Point(143, 53);
            comboBox1.Margin = new Padding(2, 1, 2, 1);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(164, 23);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // runButton
            // 
            runButton.Location = new Point(665, 317);
            runButton.Name = "runButton";
            runButton.Size = new Size(75, 23);
            runButton.TabIndex = 1;
            runButton.Text = "Run";
            runButton.UseVisualStyleBackColor = true;
            runButton.Click += runButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(788, 377);
            Controls.Add(runButton);
            Controls.Add(comboBox1);
            Margin = new Padding(2, 1, 2, 1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion
        private FolderBrowserDialog sourcePathDialog;
        private FolderBrowserDialog outPathDialog;
        private ComboBox comboBox1;
        private Button runButton;
    }
}