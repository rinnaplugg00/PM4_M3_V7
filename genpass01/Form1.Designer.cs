namespace genpass01
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.NumericUpDown numericUpDownLength;
        private System.Windows.Forms.Button buttonGenerate;
        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.Button buttonCopy;
        private System.Windows.Forms.Label labelLength;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.Label labelStrength;
        private System.Windows.Forms.ListBox listBoxHistory;
        private System.Windows.Forms.Label labelHistory;
        private System.Windows.Forms.CheckBox checkBoxLower;
        private System.Windows.Forms.CheckBox checkBoxUpper;
        private System.Windows.Forms.CheckBox checkBoxDigits;
        private System.Windows.Forms.CheckBox checkBoxSymbols;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            numericUpDownLength = new NumericUpDown();
            buttonGenerate = new Button();
            textBoxPassword = new TextBox();
            buttonCopy = new Button();
            labelLength = new Label();
            labelPassword = new Label();
            labelStrength = new Label();
            listBoxHistory = new ListBox();
            labelHistory = new Label();
            checkBoxLower = new CheckBox();
            checkBoxUpper = new CheckBox();
            checkBoxDigits = new CheckBox();
            checkBoxSymbols = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLength).BeginInit();
            SuspendLayout();
            // 
            // numericUpDownLength
            // 
            numericUpDownLength.Location = new Point(140, 22);
            numericUpDownLength.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            numericUpDownLength.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownLength.Name = "numericUpDownLength";
            numericUpDownLength.Size = new Size(80, 25);
            numericUpDownLength.TabIndex = 1;
            numericUpDownLength.Value = new decimal(new int[] { 12, 0, 0, 0 });
            // 
            // buttonGenerate
            // 
            buttonGenerate.BackColor = Color.Maroon;
            buttonGenerate.FlatStyle = FlatStyle.Flat;
            buttonGenerate.ForeColor = Color.White;
            buttonGenerate.Location = new Point(240, 20);
            buttonGenerate.Name = "buttonGenerate";
            buttonGenerate.Size = new Size(154, 27);
            buttonGenerate.TabIndex = 2;
            buttonGenerate.Text = "Сгенерировать";
            buttonGenerate.UseVisualStyleBackColor = false;
            buttonGenerate.Click += buttonGenerate_Click;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Font = new Font("Consolas", 11F);
            textBoxPassword.Location = new Point(20, 95);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.ReadOnly = true;
            textBoxPassword.Size = new Size(460, 25);
            textBoxPassword.TabIndex = 4;
            // 
            // buttonCopy
            // 
            buttonCopy.BackColor = Color.Maroon;
            buttonCopy.FlatStyle = FlatStyle.Flat;
            buttonCopy.ForeColor = Color.White;
            buttonCopy.Location = new Point(490, 95);
            buttonCopy.Name = "buttonCopy";
            buttonCopy.Size = new Size(39, 30);
            buttonCopy.TabIndex = 5;
            buttonCopy.Text = "📋";
            buttonCopy.UseVisualStyleBackColor = false;
            buttonCopy.Click += buttonCopy_Click;
            // 
            // labelLength
            // 
            labelLength.AutoSize = true;
            labelLength.Location = new Point(20, 25);
            labelLength.Name = "labelLength";
            labelLength.Size = new Size(101, 19);
            labelLength.TabIndex = 0;
            labelLength.Text = "Длина пароля:";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Location = new Point(20, 70);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(59, 19);
            labelPassword.TabIndex = 3;
            labelPassword.Text = "Пароль:";
            // 
            // labelStrength
            // 
            labelStrength.AutoSize = true;
            labelStrength.Location = new Point(20, 190);
            labelStrength.Name = "labelStrength";
            labelStrength.Size = new Size(0, 19);
            labelStrength.TabIndex = 10;
            // 
            // listBoxHistory
            // 
            listBoxHistory.Font = new Font("Consolas", 10F);
            listBoxHistory.HorizontalScrollbar = true;
            listBoxHistory.ItemHeight = 15;
            listBoxHistory.Location = new Point(20, 250);
            listBoxHistory.Name = "listBoxHistory";
            listBoxHistory.Size = new Size(560, 319);
            listBoxHistory.TabIndex = 12;
            // 
            // labelHistory
            // 
            labelHistory.AutoSize = true;
            labelHistory.Location = new Point(20, 220);
            labelHistory.Name = "labelHistory";
            labelHistory.Size = new Size(122, 19);
            labelHistory.TabIndex = 11;
            labelHistory.Text = "История паролей:";
            // 
            // checkBoxLower
            // 
            checkBoxLower.Checked = true;
            checkBoxLower.CheckState = CheckState.Checked;
            checkBoxLower.Location = new Point(36, 150);
            checkBoxLower.Name = "checkBoxLower";
            checkBoxLower.Size = new Size(59, 24);
            checkBoxLower.TabIndex = 6;
            checkBoxLower.Text = "abc";
            // 
            // checkBoxUpper
            // 
            checkBoxUpper.Checked = true;
            checkBoxUpper.CheckState = CheckState.Checked;
            checkBoxUpper.Location = new Point(116, 150);
            checkBoxUpper.Name = "checkBoxUpper";
            checkBoxUpper.Size = new Size(64, 24);
            checkBoxUpper.TabIndex = 7;
            checkBoxUpper.Text = "ABC";
            checkBoxUpper.CheckedChanged += checkBoxUpper_CheckedChanged;
            // 
            // checkBoxDigits
            // 
            checkBoxDigits.Checked = true;
            checkBoxDigits.CheckState = CheckState.Checked;
            checkBoxDigits.Location = new Point(204, 150);
            checkBoxDigits.Name = "checkBoxDigits";
            checkBoxDigits.Size = new Size(59, 24);
            checkBoxDigits.TabIndex = 8;
            checkBoxDigits.Text = "123";
            checkBoxDigits.CheckedChanged += checkBoxDigits_CheckedChanged;
            // 
            // checkBoxSymbols
            // 
            checkBoxSymbols.BackColor = Color.WhiteSmoke;
            checkBoxSymbols.Checked = true;
            checkBoxSymbols.CheckState = CheckState.Checked;
            checkBoxSymbols.Location = new Point(280, 150);
            checkBoxSymbols.Name = "checkBoxSymbols";
            checkBoxSymbols.Size = new Size(56, 24);
            checkBoxSymbols.TabIndex = 9;
            checkBoxSymbols.Text = "#$&";
            checkBoxSymbols.UseVisualStyleBackColor = false;
            checkBoxSymbols.CheckedChanged += checkBoxSymbols_CheckedChanged;
            // 
            // Form1
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(600, 600);
            Controls.Add(labelLength);
            Controls.Add(numericUpDownLength);
            Controls.Add(buttonGenerate);
            Controls.Add(labelPassword);
            Controls.Add(textBoxPassword);
            Controls.Add(buttonCopy);
            Controls.Add(checkBoxLower);
            Controls.Add(checkBoxUpper);
            Controls.Add(checkBoxDigits);
            Controls.Add(checkBoxSymbols);
            Controls.Add(labelStrength);
            Controls.Add(labelHistory);
            Controls.Add(listBoxHistory);
            Font = new Font("Segoe UI", 10F);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Генератор паролей";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownLength).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
