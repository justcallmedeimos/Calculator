using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {

        int sayi1;
        int sayi2;
        char islem;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            richTextBox1.ReadOnly = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += button1.Text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += button2.Text;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += button3.Text;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += button4.Text;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += button5.Text;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += button6.Text;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += button7.Text;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += button8.Text;
        }
        private void button9_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += button9.Text;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            richTextBox1.Text += button10.Text;
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        // artı
        private void button11_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "")
            {
                return;
            }
            sayi1 = Convert.ToInt32(richTextBox1.Text);
            richTextBox1.Clear();
            islem = '+';
        }

        // eksi
        private void button12_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "")
            {
                return;
            }
            sayi1 = Convert.ToInt32(richTextBox1.Text);
            richTextBox1.Clear();
            islem = '-';
        }

        // çarpı
        private void button13_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "")
            {
                return;
            }
            sayi1 = Convert.ToInt32(richTextBox1.Text);
            richTextBox1.Clear();
            islem = '*';
        }

        // eşittir
        private void button14_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "")
            {
                return;
            }
            sayi2 = Convert.ToInt32(richTextBox1.Text);

            if (islem == '+')
            {
                float cevap = sayi1 + sayi2;
                richTextBox1.Text = cevap.ToString();
            }

            else if (islem == '-')
            {
                float cevap = sayi1 - sayi2;
                richTextBox1.Text = cevap.ToString();
            }

            else if (islem == '*')
            {
                float cevap = sayi1 * sayi2;
                richTextBox1.Text = cevap.ToString();
            }

        }

        // reset tuşu
        private void button15_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            sayi1 = 0;
            sayi2 = 0;
        }
    }
}
