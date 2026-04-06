using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PK3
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

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, z; // переменные

            // пытаем преобразовать строку из textBox1.Text в число (не обезательно целое)
            bool rez1 = double.TryParse(textBox1.Text, out x); 

            if (rez1 == false)
            {
                MessageBox.Show("Неверный формат числа " + textBox1.Text + "!");
                return;
            }

            bool rez2 = double.TryParse(textBox2.Text, out y);

            if (rez2 == false)
            {
                MessageBox.Show("Неверный формат числа " + textBox2.Text + "!");
                return;
            }

            z = 2 * (Math.Sin(x) + Math.Cos(y)) / 4;

            string zStr = z.ToString();

            label4.Text = zStr;
            return;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }


        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
