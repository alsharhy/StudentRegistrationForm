using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;

namespace StudentRegistrationForm
{
    public partial class frmRegistration : Form
    {
        public frmRegistration()
        {
            InitializeComponent();
            AddCountries();
        }

        private void AddCountries()
        {
            cmbCountry.Items.Add("Yemen");
            cmbCountry.Items.Add("Egypt");
            cmbCountry.Items.Add("Oman");
            cmbCountry.Items.Add("Qatar");
            cmbCountry.Items.Add("Palestine");
            cmbCountry.Items.Add("Syria");

            cmbCountry.SelectedIndex = 0;
        }

        private void frmRegistration_Load(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Enter a valid email address!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (!rdoMale.Checked && !rdoFemale.Checked && !rdoOther.Checked)
            {
                MessageBox.Show("Please select a gender!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCountry.SelectedItem == null)
            {
                MessageBox.Show("Please select a country!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCountry.Focus();
                return;
            }

            if (lblSelectedColor.Text == "No Color Selected")
            {
                MessageBox.Show("Please select your favorite color!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // جمع القيم
            string name = txtName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other";
            string birthdate = dtpBirthdate.Value.ToShortDateString();
            string country;
            if (cmbCountry.SelectedItem != null)
                country = cmbCountry.SelectedItem.ToString();
            else
                country = "Not Selected";
            string color = lblSelectedColor.Text.Replace("Selected Color: ", "");

            // عرض النتائج في lblResult باستخدام string.Format
            lblResult.Text = string.Format(
                "Name: {0}\nEmail: {1}\nGender: {2}\nBirthdate: {3}\nCountry: {4}\nFavorite Color: {5}",
                name, email, gender, birthdate, country, color
            );
        }

        private void cmbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                lblSelectedColor.Text = "Selected Color: " + colorDialog.Color.Name;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            rdoMale.Checked = false;
            rdoFemale.Checked = false;
            rdoOther.Checked = false;
            cmbCountry.SelectedIndex = -1;
            dtpBirthdate.Value = DateTime.Now;
            lblSelectedColor.Text = "No Color Selected";
            lblResult.Text = "";
            picStudent.Image = null;
            txtName.Focus();
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                picStudent.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please fill in at least Name and Email before saving!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string country;
            if (cmbCountry.SelectedItem != null)
                country = cmbCountry.SelectedItem.ToString();
            else
                country = "Not Selected";

            string data = txtName.Text + "\n" +
                          txtEmail.Text + "\n" +
                          txtPassword.Text + "\n" +
                          (rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other") + "\n" +
                          dtpBirthdate.Value.ToShortDateString() + "\n" +
                          country + "\n" +
                          lblSelectedColor.Text.Replace("Selected Color: ", "") + "\n" +
                          (picStudent.Image != null ? "student_picture.jpg" : "NoImage") + "\n";

            File.WriteAllText("student_data.txt", data);

            if (picStudent.Image != null)
            {
                picStudent.Image.Save("student_picture.jpg");
            }

            MessageBox.Show("Data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLoad_Click(object sender, EventArgs e) 
{ 
    // Check if file exists 
    if (!File.Exists("student_data.txt")) 
    { 
        MessageBox.Show("No saved data found!", "Error", 
MessageBoxButtons.OK, MessageBoxIcon.Error); 
        return; 
    } 
 
    // Read all lines from the text file 
    string[] lines = File.ReadAllLines("student_data.txt"); 
 
    // Ensure file has the expected number of lines 
    if (lines.Length < 8) 
    { 
        MessageBox.Show("Saved data is incomplete or corrupted!", "Error", 
MessageBoxButtons.OK, MessageBoxIcon.Error); 
        return; 
    } 
 
    // Populate form fields 
    txtName.Text = lines[0]; 
    txtEmail.Text = lines[1]; 
    txtPassword.Text = lines[2]; 
 
    if (lines[3] == "Male") rdoMale.Checked = true; 
    else if (lines[3] == "Female") rdoFemale.Checked = true; 
    else rdoOther.Checked = true; 
 
    dtpBirthdate.Value = DateTime.Parse(lines[4]); 
    cmbCountry.SelectedItem = lines[5]; 
    lblSelectedColor.Text = "Selected Color: " + lines[6]; 
 
    // Load image if available 
    if (File.Exists("student_picture.jpg") && lines[7] == "student_picture.jpg") 
    { 
        picStudent.Image = Image.FromFile("student_picture.jpg"); 
    } 
    else 
    { 
        picStudent.Image = null; 
    } 
 
    MessageBox.Show("Data loaded successfully!", "Success", 
MessageBoxButtons.OK, MessageBoxIcon.Information); 
}
    }
}