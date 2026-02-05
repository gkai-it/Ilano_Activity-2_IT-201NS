using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Ilano_Activity_2_IT_201NS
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
            label1.Text = "Hello, World!";
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        
            private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double hours = double.Parse(txtHours.Text);
                double rate = double.Parse(txtRate.Text);

                double grossSalary = hours * rate;

                txtSalary.Text = grossSalary.ToString("0.00");
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers",
                                "error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }



        private void button2_Click(object sender, EventArgs e)
        {
            txtHours.Clear();
            txtRate.Clear();
            txtSalary.Clear();
            txtHours.Focus();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSalary_TextChanged(object sender, EventArgs e)
        {
            txtSalary.ReadOnly = true; // Gross Salary
        }

        private void txtRate_TextChanged(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}