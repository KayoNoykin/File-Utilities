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
            SuspendLayout();
            // 
            // functionComboBox
            // 
            functionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            functionComboBox.FormattingEnabled = true;
            functionComboBox.Items.AddRange(new object[] { "Copy Files", "Move Files", "Convert Decimal to Hexadecimal" });
            functionComboBox.Location = new Point(266, 113);
            functionComboBox.Margin = new Padding(4, 2, 4, 2);
            functionComboBox.Name = "functionComboBox";
            functionComboBox.Size = new Size(301, 40);
            functionComboBox.TabIndex = 0;
            functionComboBox.SelectedIndexChanged += functionComboBox_SelectedIndexChanged;
            // 
            // runButton
            // 
            runButton.Location = new Point(1235, 676);
            runButton.Margin = new Padding(6, 6, 6, 6);
            runButton.Name = "runButton";
            runButton.Size = new Size(139, 49);
            runButton.TabIndex = 1;
            runButton.Text = "Run";
            runButton.UseVisualStyleBackColor = true;
            runButton.Click += runButton_Click;
            // 
            // sourcePathTextBox
            // 
            sourcePathTextBox.Location = new Point(266, 286);
            sourcePathTextBox.Margin = new Padding(6, 6, 6, 6);
            sourcePathTextBox.Name = "sourcePathTextBox";
            sourcePathTextBox.Size = new Size(715, 39);
            sourcePathTextBox.TabIndex = 2;
            // 
            // sourcePathDialogButton
            // 
            sourcePathDialogButton.Location = new Point(995, 286);
            sourcePathDialogButton.Margin = new Padding(6, 6, 6, 6);
            sourcePathDialogButton.Name = "sourcePathDialogButton";
            sourcePathDialogButton.Size = new Size(139, 49);
            sourcePathDialogButton.TabIndex = 3;
            sourcePathDialogButton.Text = "Open";
            sourcePathDialogButton.UseVisualStyleBackColor = true;
            sourcePathDialogButton.Click += sourcePathDialogButton_Click;
            // 
            // outPathDialogButton
            // 
            outPathDialogButton.Location = new Point(995, 410);
            outPathDialogButton.Margin = new Padding(6, 6, 6, 6);
            outPathDialogButton.Name = "outPathDialogButton";
            outPathDialogButton.Size = new Size(139, 49);
            outPathDialogButton.TabIndex = 5;
            outPathDialogButton.Text = "Open";
            outPathDialogButton.UseVisualStyleBackColor = true;
            outPathDialogButton.Click += outPathDialogButton_Click;
            // 
            // outPathTextBox
            // 
            outPathTextBox.Location = new Point(266, 410);
            outPathTextBox.Margin = new Padding(6, 6, 6, 6);
            outPathTextBox.Name = "outPathTextBox";
            outPathTextBox.Size = new Size(715, 39);
            outPathTextBox.TabIndex = 4;
            // 
            // offsetComboBox
            // 
            offsetComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            offsetComboBox.FormattingEnabled = true;
            offsetComboBox.Items.AddRange(new object[] { "No Offset", "Weapon - 0x00000000", "Armor - 0x10000000", "Accessories - 0x20000000", "Goods - 0x40000000", "Custom - input in other box" });
            offsetComboBox.Location = new Point(266, 550);
            offsetComboBox.Margin = new Padding(6, 6, 6, 6);
            offsetComboBox.Name = "offsetComboBox";
            offsetComboBox.Size = new Size(301, 40);
            offsetComboBox.TabIndex = 6;
            offsetComboBox.SelectedIndexChanged += offsetComboBox_SelectedIndexChanged;
            // 
            // customOffsetTextBox
            // 
            customOffsetTextBox.Location = new Point(266, 655);
            customOffsetTextBox.Margin = new Padding(6, 6, 6, 6);
            customOffsetTextBox.Name = "customOffsetTextBox";
            customOffsetTextBox.Size = new Size(182, 39);
            customOffsetTextBox.TabIndex = 7;
            // 
            // functionLabel
            // 
            functionLabel.AutoSize = true;
            functionLabel.Location = new Point(266, 79);
            functionLabel.Name = "functionLabel";
            functionLabel.Size = new Size(107, 32);
            functionLabel.TabIndex = 8;
            functionLabel.Text = "Function";
            // 
            // sourceLabel
            // 
            sourceLabel.AutoSize = true;
            sourceLabel.Location = new Point(266, 248);
            sourceLabel.Name = "sourceLabel";
            sourceLabel.Size = new Size(87, 32);
            sourceLabel.TabIndex = 9;
            sourceLabel.Text = "Source";
            // 
            // outLabel
            // 
            outLabel.AutoSize = true;
            outLabel.Location = new Point(266, 372);
            outLabel.Name = "outLabel";
            outLabel.Size = new Size(90, 32);
            outLabel.TabIndex = 10;
            outLabel.Text = "Output";
            // 
            // offsetLabel
            // 
            offsetLabel.AutoSize = true;
            offsetLabel.Location = new Point(266, 512);
            offsetLabel.Name = "offsetLabel";
            offsetLabel.Size = new Size(79, 32);
            offsetLabel.TabIndex = 11;
            offsetLabel.Text = "Offset";
            // 
            // customOffsetLabel
            // 
            customOffsetLabel.AutoSize = true;
            customOffsetLabel.Location = new Point(266, 617);
            customOffsetLabel.Name = "customOffsetLabel";
            customOffsetLabel.Size = new Size(231, 32);
            customOffsetLabel.TabIndex = 12;
            customOffsetLabel.Text = "Input Custom Offset";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1463, 804);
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
            Margin = new Padding(4, 2, 4, 2);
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
    }
}