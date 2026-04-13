using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MathExpressionCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtX.Text, out double x))
            {
                MessageBox.Show("Пожалуйста, введите корректное число для x", "Ошибка ввода");
                txtX.Focus();
                return;
            }
            if (!double.TryParse(txtY.Text, out double y))
            {
                MessageBox.Show("Пожалуйста, введите корректное число для y", "Ошибка ввода");
                txtY.Focus();
                return;
            }
            double result = (3 * Math.Sin(x) + 6 * Math.Cos(y)) / 2;
            lblResult.Text = $"{result:F4}";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
