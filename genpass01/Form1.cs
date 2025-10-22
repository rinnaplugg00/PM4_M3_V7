using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace genpass01
{
    public partial class Form1 : Form
    {
        private readonly string historyFile = "passwords.txt";

        public Form1()
        {
            InitializeComponent();
            LoadHistory();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            int length = (int)numericUpDownLength.Value;
            string password = GeneratePassword(length);
            textBoxPassword.Text = password;
            UpdateStrengthLabel(password);
            SaveToHistory(password);
        }

        private string GeneratePassword(int length)
        {
            StringBuilder validChars = new StringBuilder();

            if (checkBoxLower.Checked) validChars.Append("abcdefghijklmnopqrstuvwxyz");
            if (checkBoxUpper.Checked) validChars.Append("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
            if (checkBoxDigits.Checked) validChars.Append("0123456789");
            if (checkBoxSymbols.Checked) validChars.Append("!@#$%^&*()-_=+[]{};:,.<>?");

            if (validChars.Length == 0)
            {
                MessageBox.Show("Выберите хотя бы один тип символов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return "";
            }

            char[] chars = new char[Math.Max(1, length)];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                byte[] data = new byte[chars.Length];
                rng.GetBytes(data);
                for (int i = 0; i < chars.Length; i++)
                    chars[i] = validChars[data[i] % validChars.Length];
            }

            return new string(chars);
        }

        private void buttonCopy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxPassword.Text))
            {
                MessageBox.Show("Нет пароля для копирования.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Clipboard.SetText(textBoxPassword.Text);
            MessageBox.Show("Пароль скопирован в буфер обмена.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateStrengthLabel(string password)
        {
            int score = 0;
            if (password.Length >= 8) score++;
            if (password.Any(char.IsUpper)) score++;
            if (password.Any(char.IsLower)) score++;
            if (password.Any(char.IsDigit)) score++;
            if (password.Any(ch => "!@#$%^&*()-_=+[]{};:,.<>?".Contains(ch))) score++;

            if (score <= 2)
            {
                labelStrength.Text = "Сложность: слабый";
                labelStrength.ForeColor = System.Drawing.Color.Red;
            }
            else if (score == 3 || score == 4)
            {
                labelStrength.Text = "Сложность: средний";
                labelStrength.ForeColor = System.Drawing.Color.DarkOrange;
            }
            else
            {
                labelStrength.Text = "Сложность: сильный";
                labelStrength.ForeColor = System.Drawing.Color.Green;
            }
        }

        private void SaveToHistory(string password)
        {
            if (string.IsNullOrEmpty(password)) return;

            listBoxHistory.Items.Insert(0, $"{DateTime.Now:HH:mm:ss}  {password}");
            try
            {
                File.AppendAllText(historyFile, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {password}{Environment.NewLine}");
            }
            catch { }
        }

        private void LoadHistory()
        {
            if (File.Exists(historyFile))
            {
                string[] lines = File.ReadAllLines(historyFile);
                foreach (string line in lines.Reverse())
                    listBoxHistory.Items.Add(line);
            }
        }

        private void checkBoxUpper_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBoxSymbols_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBoxDigits_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
