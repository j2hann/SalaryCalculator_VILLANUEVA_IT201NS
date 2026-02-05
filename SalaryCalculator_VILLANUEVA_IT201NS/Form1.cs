using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalaryCalculator_VILLANUEVA_IT201NS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox3.Enabled = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double value1, value2;

            double.TryParse(textBox1.Text, out value1);
            double.TryParse(textBox2.Text, out value2);

            textBox3.Text = (value1 * value2 * 24).ToString("F2");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
