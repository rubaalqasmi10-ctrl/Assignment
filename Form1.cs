using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
            //comboBox1.Items.Add("Yemen");
            //comboBox1.Items.Add("Egypt");
            //comboBox1.Items.Add("Qatar");
            //comboBox1.Items.Add("Palestine");
            //comboBox1.Items.Add("Syria");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Collecting input value
            string name = textBox1.Text;
            string email = textBox2.Text;
            string password = textBox3.Text;
            string country = comboBox1.SelectedItem?.ToString() ?? "Not Selected";
            string birthdate = dateTimePicker1.Value.ToShortDateString();
            string gender = radioButton1.Checked ? "Male" : radioButton2.Checked ? "Female":"other";
           
            
            //Display result
            IbIResult.Text=$"Username:{name}\nEmail{email}\nGender:{gender}\n"+$"Birthdate::{birthdate}\nCountry:{country}";
           
            
            //Validate Name
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Name is required!", "Validtion Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            //validate Email
            if (!Regex.IsMatch(textBox2.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Enter a valid address!", "validtion Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            //Validate Password
            if (textBox3.Text.Length < 6)
            {
                MessageBox.Show("Password must be at Least 6 Characters!", "Validation Error", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }
            
            
            //validation Gender Selection
             if(!radioButton1.Checked&&!radioButton2.Checked&& radioButton3.Checked)
            {
                MessageBox.Show("Please select a gender!", "validtionError", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            
            }
            
             
             //validation Country
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("please select  a country !", "validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return;
            }
           
            
            //All validation pass ->Proceed with display data
            string Username = textBox1.Text;
            string Email = textBox1.Text;
            string Password = textBox1.Text;
            string Country = comboBox1.SelectedItem.ToString();
            string Birthdate = dateTimePicker1.Value.ToShortDateString();
           
            
            //Display result
            IbIResult.Text = $"Username:{name}\nEmail:{email}\nGender:{gender}\n" + $"Birthdate::{birthdate}\nCountry:{country}";

        }
        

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

        private void button2_Click(object sender, EventArgs e)
        {
            //Clear Text fileds
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";

            //Unchecked radio buttom
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;

            //Reset dropdown list selection
            comboBox1.SelectedIndex = -1;

            //Reset  Date Picker to current date
            dateTimePicker1.Value = DateTime.Now;

            //Clear result label
            IbIResult.Text = "";



            //Clear picture
            pictureBox1.Image = null;
            //Set foucs back to the first input filed
            textBox1.Focus();



        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Create an OpenFileDialog
            OpenFileDialog openFileDialog = new OpenFileDialog();

            //Set file filters (allow only image 
             openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if(openFileDialog.ShowDialog()==DialogResult.OK)
            {
                //Display selected image in PictureBox
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
                  
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //Validate Fileds  before saving
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("please fill in at least Name and Email before saving!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
           
            }


            //prepare data in a Structured text format
            string data = $"{textBox1.Text}\n" +
                $"{textBox2.Text}\n" +
                $"{textBox3.Text}\n" +
                $"{(radioButton1.Checked ? "Male" : radioButton2.Checked ? "Famale" : "other")}\n " +
                $"{dateTimePicker1.Value.ToShortDateString()}\n" +
                $"{comboBox1.SelectedItem?.ToString()}\n" +
                $"{(pictureBox1.Image != null ? "Student_picture.jpg" : "NoImage")}\n";
            
            
            //save to text file
            File.WriteAllText("Student_data.txt", data);
           
            
            // savethe image if available
            if(pictureBox1.Image!=null)
            {
                pictureBox1.Image.Save("student_picture.jpg");
            }
            MessageBox.Show("Data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //Click if file Exists
            if (!File.Exists("Student_data.txt"))
            {
                MessageBox.Show("No saved data found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //Read all lines from the text file
            string[] lines = File.ReadAllLines("Student_data.txt");

            //Ensure file has the expected number of lines
            if (lines.Length < 8)
            {
                MessageBox.Show("saved data is incomplete or corrupted!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
                //populate form fileds
                textBox1.Text = lines[0];
                textBox2.Text = lines[1];
                textBox3.Text = lines[2];

          
            if (lines[3] == "Male") radioButton1.Checked = true;
           
            else if (lines[3] == "Female") radioButton2.Checked = true;
            
            else radioButton3.Checked = true;

            dateTimePicker1.Value = DateTime.Parse(lines[4]);
            comboBox1.SelectedItem = lines[5];

            //Load image if available
            if (File.Exists("Student_picture.jpg") && lines[6] == "Student_picture.jpg")
            {
                pictureBox1.Image = Image.FromFile("Student_picture.jpg");

            }
            else
            {
                pictureBox1.Image = null;
            }
            MessageBox.Show("Data loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

