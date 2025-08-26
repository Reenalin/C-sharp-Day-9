using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {  
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();
            string ageText = textBox2.Text.Trim();

            
            string pattern = @"^[A-Z][a-zA-Z]*\s[A-Z][a-zA-Z]*$";

            
            if (!Regex.IsMatch(name, pattern))
            {
                label1.Text = "Invalid Name";
                label1.ForeColor = Color.Red;
                textBox3.Text = "Please enter valid name";
                return;
            }
            else
            {
                label1.Text = "Valid Name";
                label1.ForeColor = Color.Green;
            }

           
            if (!int.TryParse(ageText, out int age))
            {
                textBox3.Text = "Please enter valid age!";    
                return;
            }

            
            if (age < 18)
            {
                textBox3.Text = $"My name is {name}, age is {age}. Not eligible.";
            }
            else 
            {
                textBox3.Text = $"My name is {name}, age is {age}. Eligible.";
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
