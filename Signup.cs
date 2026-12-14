using DBapplication;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A.X.I.S
{
    public partial class Signup : Form
    {
        Controller controllerObj = new Controller();

        public Signup()
        {
            InitializeComponent();
        }

        private void Signup_Load(object sender, EventArgs e)
        {
            DataTable schools = controllerObj.SelectAllSchools();
            cmbSchool.DataSource = schools;
            cmbSchool.DisplayMember = "Name";
            cmbSchool.ValueMember = "CEEB";
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            string fname = txtFname.Text.Trim();
            string lname = txtLname.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string grade = txtGrade.Text.Trim();
            string governorate = txtGovernorate.Text.Trim();
            string street = txtStreet.Text.Trim();
            string password = txtPassword.Text;

            if (fname == "" || lname == "" || email == "" || password == "")
            {
                MessageBox.Show("Please fill in your name, email and password.");
                return;
            }

            int sid;
            if (!int.TryParse(txtSID.Text.Trim(), out sid))
            {
                MessageBox.Show("Student ID must be a number.");
                return;
            }

            int age;
            if (!int.TryParse(txtAge.Text.Trim(), out age) || age < 7 || age > 20)
            {
                MessageBox.Show("Age must be a number between 7 and 20.");
                return;
            }

            if (!email.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email.");
                return;
            }

            if (cmbSchool.SelectedValue == null)
            {
                MessageBox.Show("Please choose your school.");
                return;
            }

            if (password != txtConfirmPassword.Text)
            {
                MessageBox.Show("The passwords do not match.");
                return;
            }

            int result = controllerObj.InsertStudent(sid, fname, lname, age, email, password, grade, governorate, street, cmbSchool.SelectedValue.ToString());
            if (result == 0)
            {
                MessageBox.Show("Sign up failed. The Student ID or email may already be registered.");
                return;
            }

            if (phone != "")
            {
                controllerObj.InsertStudentPhone(sid, phone);
            }

            MessageBox.Show("Account created successfully. You can log in now.");
            new Login().Show();
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Close();
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            new Guest().Show();
            this.Close();
        }
    }
}
