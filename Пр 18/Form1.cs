using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Пр_18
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }
        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(textBox1.Text, out int number))
                    MessageBox.Show("Ошибка: нужно ввести только цифры!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (!int.TryParse(textBox2.Text, out int number1))
                    MessageBox.Show("Ошибка: нужно ввести только цифры!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (!int.TryParse(textBox3.Text, out int number2))
                    MessageBox.Show("Ошибка: нужно ввести только цифры!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                double x, a, b, c;
                double v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12;
                a = Convert.ToDouble(textBox1.Text);
                b = Convert.ToDouble(textBox2.Text);
                c = Convert.ToDouble(textBox3.Text);
                v9 = 0.5;
                v1 = Math.Pow(10, 3);
                v2 = Math.Pow(a, 4);
                v3 = Math.Pow(b, v9);
                v4 = Math.Pow(c, -3);
                v5 = Math.Pow(a, -2);
                v6 = v1 * v2;
                v7 = v6 * v3;
                v8 = v7 * v4;
                v10 = Math.Log10(v8);
                v11 = 0.4 * v5;
                v12 = v11 * b;
                x = v10 + v12;
                x = Math.Round(x, 4, MidpointRounding.AwayFromZero);
                textBox4.Text = x.ToString();
            }
            catch (FormatException ex)
            {
                HandleError(ex);
            }
        }
        static void HandleError(FormatException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nОшибка: {ex.Message}");
            Console.ResetColor();
        }

        private void вычислитьToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {

                if (!int.TryParse(textBox1.Text, out int number))
                    MessageBox.Show("Ошибка: нужно ввести только цифры!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (!int.TryParse(textBox2.Text, out int number1))
                    MessageBox.Show("Ошибка: нужно ввести только цифры!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (!int.TryParse(textBox3.Text, out int number2))
                    MessageBox.Show("Ошибка: нужно ввести только цифры!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                double x, a, b, c;
                double v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12;
                a = Convert.ToDouble(textBox1.Text);
                b = Convert.ToDouble(textBox2.Text);
                c = Convert.ToDouble(textBox3.Text);
                v9 = 0.5;
                v1 = Math.Pow(10, 3);
                v2 = Math.Pow(a, 4);
                v3 = Math.Pow(b, v9);
                v4 = Math.Pow(c, -3);
                v5 = Math.Pow(a, -2);
                v6 = v1 * v2;
                v7 = v6 * v3;
                v8 = v7 * v4;
                v10 = Math.Log10(v8);
                v11 = 0.4 * v5;
                v12 = v11 * b;
                x = v10 + v12;
                x=Math.Round(x, 4, MidpointRounding.AwayFromZero);
                textBox4.Text = x.ToString();
            }
            catch (FormatException ex)
            {
                HandleError(ex);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void оПрограммеToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form2 newF = new Form2();
            newF.Show();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            textBox4.ReadOnly = true;
        }
    }
}
