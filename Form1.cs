using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace калькулятор_Синергия
{
    public partial class Form1 : Form
    {
        private string currentCalculation = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void button_Click(object sender, EventArgs e)
        {
            currentCalculation += (sender as Button).Text;
            textBox1.Text = currentCalculation;
        }

        private void button_Equals_Click(object sender, EventArgs e)
        {
            try
            {
                textBox1.Text = new DataTable().Compute(currentCalculation, null).ToString();
                currentCalculation = textBox1.Text;
                
            }
            catch (Exception ex)
            {
                textBox1.Text = "0";
                currentCalculation = "";
            }
            
            
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            currentCalculation = "";
        }

        private void button_ClearEntry_Click(object sender, EventArgs e)
        {
            if (currentCalculation.Length > 0)
            {
                currentCalculation = currentCalculation.Remove(currentCalculation.Length - 1, 1);
            }

            textBox1.Text = currentCalculation;
        }
    }
}
