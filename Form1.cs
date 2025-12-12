using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pr_18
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Result();
        }

        private void Calculator_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Идёт вычисление...");
            Result();
        }

        private double CalculateResult(double a, double b)
        {
            double v1 = a + Math.Sqrt(a * b);
            double v2 = Math.Sqrt(Math.Pow(a, 2) + a * b);
            double v3 = Math.Sqrt(Math.Pow(b, 2) + a * Math.Pow(b, 2));
            double v4 = b + Math.Sqrt(a * b);
            double v5 = Math.Sqrt(Math.Pow(a, 3) * b);
            double v6 = Math.Pow(b, 3) + Math.Sqrt(Math.Pow(b, 3) * a);
            double v7 = 2 * a * b;
            double diff = v1 / v2 - v3 / v4;
            if (diff == 0)
                throw new DivideByZeroException("Невозможно возвести 0 в степень -2.");
            return Math.Pow(diff, -2) - v5 + v6 / v7;
        }

        private void Result()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text)) //введены ли значения в оба текстовых поля 
                {
                    textBox3.Text = ""; //очистка результата
                    return;
                }
                double a = Convert.ToDouble(textBox1.Text);
                double b = Convert.ToDouble(textBox2.Text);
                if (a * b < 0)
                {
                    textBox3.Text = "a·b < 0 — не определён";
                    return;
                }
                if (a < 0 || b < 0)
                {
                    textBox3.Text = "a и b >= 0";
                    return;
                }
                double result = CalculateResult(a, b);
                textBox3.Text = result.ToString("0.#####");
            }
            catch (FormatException)
            {
                textBox3.Text = "Некорректный ввод";
            }
            catch (DivideByZeroException ex)
            {
                textBox3.Text = "Деление на 0 " + ex.Message;
            }
            catch (Exception ex)
            {
                textBox3.Text = "Ошибка: " + ex.Message;
            }
        }

        private void решениеToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Result();
        }

        private void выходToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void очиститьToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Надеюсь вам понравилось. Спасибо!");
            Close();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
        }
    }
}