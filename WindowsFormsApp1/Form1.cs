using System;
using System.Windows.Forms;

namespace Labwork03_Geraskin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Объявляем переменные для x и y
            double x, y, result;

            // Пробуем преобразовать введенные значения в числа
            bool isXValid = double.TryParse(textBox1.Text, out x);
            bool isYValid = double.TryParse(textBox2.Text, out y);

            // Проверяем корректность ввода для x
            if (!isXValid)
            {
                MessageBox.Show("Ошибка: введите корректное число для x", "Ошибка ввода");
                return;
            }

            // Проверяем корректность ввода для y
            if (!isYValid)
            {
                MessageBox.Show("Ошибка: введите корректное число для y", "Ошибка ввода");
                return;
            }

            // Вычисляем выражение: (3 * sin(x) + 6 * cos(y)) / 2
            result = (3 * Math.Sin(x) + 6 * Math.Cos(y)) / 2;

            // Выводим результат в label2
            label2.Text = result.ToString("F4");
        }
    }
}