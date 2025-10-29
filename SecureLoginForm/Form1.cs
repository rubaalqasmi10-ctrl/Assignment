using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecureLoginForm
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Yemen");
            comboBox1.Items.Add("Egypt");
            comboBox1.Items.Add("Qatar");
            comboBox1.Items.Add("Palestine");
            comboBox1.Items.Add("Syria");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Collecting input value
            string name = textBox1.Text;
            string email = textBox2.Text;
            string password = textBox3.Text;
            string country = comboBox1.SelectedText?.ToString() ?? "Not Selected";
            string birthdate = dateTimePicker1.Value.ToShortDateString();
            string gender = radioButton1.Checked ? "Male" : radioButton2.Checked ? "Female":"other";
            //Display result
            IbIResult.Text=$"Username:{name}\nEmail{email}\nGender:{gender}\n"+$"Birthdate::{birthdate}\nCountry:{country}";};
        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
