namespace FileUtilitiesWinforms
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
            functionComboBox = new ComboBox();
            runButton = new Button();
            sourcePathTextBox = new TextBox();
            sourcePathDialogButton = new Button();
            outPathDialogButton = new Button();
            outPathTextBox = new TextBox();
            offsetComboBox = new ComboBox();
            customOffsetTextBox = new TextBox();
            functionLabel = new Label();
            sourceLabel = new Label();
            outLabel = new Label();
            offsetLabel = new Label();
            customOffsetLabel = new Label();
            dryrunCheckBox = new CheckBox();
            SuspendLayout();
            // 
            // functionComboBox
            // 
            functionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            functionComboBox.FormattingEnabled = true;
            functionComboBox.Items.AddRange(new object[] { "Copy Files", "Move Files", "Convert Decimal to Hexadecimal" });
            functionComboBox.Location = new Point(143, 53);
            functionComboBox.Margin = new Padding(2, 1, 2, 1);
            functionComboBox.Name = "functionComboBox";
            functionComboBox.Size = new Size(164, 23);
            functionComboBox.TabIndex = 0;
            functionComboBox.SelectedIndexChanged += functionComboBox_SelectedIndexChanged;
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
            // sourcePathTextBox
            // 
            sourcePathTextBox.Location = new Point(143, 134);
            sourcePathTextBox.Name = "sourcePathTextBox";
            sourcePathTextBox.Size = new Size(387, 23);
            sourcePathTextBox.TabIndex = 2;
            // 
            // sourcePathDialogButton
            // 
            sourcePathDialogButton.Location = new Point(536, 134);
            sourcePathDialogButton.Name = "sourcePathDialogButton";
            sourcePathDialogButton.Size = new Size(75, 23);
            sourcePathDialogButton.TabIndex = 3;
            sourcePathDialogButton.Text = "Open";
            sourcePathDialogButton.UseVisualStyleBackColor = true;
            sourcePathDialogButton.Click += sourcePathDialogButton_Click;
            // 
            // outPathDialogButton
            // 
            outPathDialogButton.Location = new Point(536, 192);
            outPathDialogButton.Name = "outPathDialogButton";
            outPathDialogButton.Size = new Size(75, 23);
            outPathDialogButton.TabIndex = 5;
            outPathDialogButton.Text = "Open";
            outPathDialogButton.UseVisualStyleBackColor = true;
            outPathDialogButton.Click += outPathDialogButton_Click;
            // 
            // outPathTextBox
            // 
            outPathTextBox.Location = new Point(143, 192);
            outPathTextBox.Name = "outPathTextBox";
            outPathTextBox.Size = new Size(387, 23);
            outPathTextBox.TabIndex = 4;
            // 
            // offsetComboBox
            // 
            offsetComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            offsetComboBox.FormattingEnabled = true;
            offsetComboBox.Items.AddRange(new object[] { "No Offset", "Weapon - 0x00000000", "Armor - 0x10000000", "Accessories - 0x20000000", "Goods - 0x40000000", "Custom - input in other box" });
            offsetComboBox.Location = new Point(143, 258);
            offsetComboBox.Name = "offsetComboBox";
            offsetComboBox.Size = new Size(164, 23);
            offsetComboBox.TabIndex = 6;
            offsetComboBox.SelectedIndexChanged += offsetComboBox_SelectedIndexChanged;
            // 
            // customOffsetTextBox
            // 
            customOffsetTextBox.Location = new Point(143, 307);
            customOffsetTextBox.Name = "customOffsetTextBox";
            customOffsetTextBox.Size = new Size(100, 23);
            customOffsetTextBox.TabIndex = 7;
            // 
            // functionLabel
            // 
            functionLabel.AutoSize = true;
            functionLabel.Location = new Point(143, 37);
            functionLabel.Margin = new Padding(2, 0, 2, 0);
            functionLabel.Name = "functionLabel";
            functionLabel.Size = new Size(54, 15);
            functionLabel.TabIndex = 8;
            functionLabel.Text = "Function";
            // 
            // sourceLabel
            // 
            sourceLabel.AutoSize = true;
            sourceLabel.Location = new Point(143, 116);
            sourceLabel.Margin = new Padding(2, 0, 2, 0);
            sourceLabel.Name = "sourceLabel";
            sourceLabel.Size = new Size(43, 15);
            sourceLabel.TabIndex = 9;
            sourceLabel.Text = "Source";
            // 
            // outLabel
            // 
            outLabel.AutoSize = true;
            outLabel.Location = new Point(143, 174);
            outLabel.Margin = new Padding(2, 0, 2, 0);
            outLabel.Name = "outLabel";
            outLabel.Size = new Size(45, 15);
            outLabel.TabIndex = 10;
            outLabel.Text = "Output";
            // 
            // offsetLabel
            // 
            offsetLabel.AutoSize = true;
            offsetLabel.Location = new Point(143, 240);
            offsetLabel.Margin = new Padding(2, 0, 2, 0);
            offsetLabel.Name = "offsetLabel";
            offsetLabel.Size = new Size(39, 15);
            offsetLabel.TabIndex = 11;
            offsetLabel.Text = "Offset";
            // 
            // customOffsetLabel
            // 
            customOffsetLabel.AutoSize = true;
            customOffsetLabel.Location = new Point(143, 289);
            customOffsetLabel.Margin = new Padding(2, 0, 2, 0);
            customOffsetLabel.Name = "customOffsetLabel";
            customOffsetLabel.Size = new Size(115, 15);
            customOffsetLabel.TabIndex = 12;
            customOffsetLabel.Text = "Input Custom Offset";
            // 
            // dryrunCheckBox
            // 
            dryrunCheckBox.AutoSize = true;
            dryrunCheckBox.Location = new Point(565, 53);
            dryrunCheckBox.Name = "dryrunCheckBox";
            dryrunCheckBox.Size = new Size(70, 19);
            dryrunCheckBox.TabIndex = 13;
            dryrunCheckBox.Text = "Dry run?";
            dryrunCheckBox.UseVisualStyleBackColor = true;
            dryrunCheckBox.Visible = false;
            dryrunCheckBox.CheckedChanged += dryrunCheckBox_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(788, 377);
            Controls.Add(dryrunCheckBox);
            Controls.Add(customOffsetLabel);
            Controls.Add(offsetLabel);
            Controls.Add(outLabel);
            Controls.Add(sourceLabel);
            Controls.Add(functionLabel);
            Controls.Add(customOffsetTextBox);
            Controls.Add(offsetComboBox);
            Controls.Add(outPathDialogButton);
            Controls.Add(outPathTextBox);
            Controls.Add(sourcePathDialogButton);
            Controls.Add(sourcePathTextBox);
            Controls.Add(runButton);
            Controls.Add(functionComboBox);
            Margin = new Padding(2, 1, 2, 1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox functionComboBox;
        private Button runButton;
        private TextBox sourcePathTextBox;
        private Button sourcePathDialogButton;
        private Button outPathDialogButton;
        private TextBox outPathTextBox;
        private ComboBox offsetComboBox;
        private TextBox customOffsetTextBox;
        private Label functionLabel;
        private Label sourceLabel;
        private Label outLabel;
        private Label offsetLabel;
        private Label customOffsetLabel;
        private CheckBox dryrunCheckBox;
    }
}