using DBapplication;
using System;
using System.Data;
using System.Windows.Forms;

namespace A.X.I.S
{
    public partial class Signup : Form
    {
        Controller controllerObj;

        public Signup()
        {
            InitializeComponent();
            controllerObj = new Controller();

            this.Load += new System.EventHandler(this.Signup_Load);
            this.cmbRole.SelectedIndexChanged += new System.EventHandler(this.cmbRole_SelectedIndexChanged);
            this.btnSignup.Click += new System.EventHandler(this.btnSignup_Click);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.btnGuest.Click += new System.EventHandler(this.btnGuest_Click);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Signup_FormClosing);
        }

        private void Signup_Load(object sender, EventArgs e)
        {
            DataTable schools = controllerObj.SelectAllSchools();
            if (schools != null && schools.Rows.Count > 0)
            {
                cmbSchool.DataSource = schools;
                cmbSchool.DisplayMember = "Name";
                cmbSchool.ValueMember = "CEEB";
            }

            cmbRole.SelectedIndex = 0;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            string role = cmbRole.SelectedItem != null ? cmbRole.SelectedItem.ToString() : "Student";

            if (role == "Student")
            {
                lblFname.Text = "First Name";
                lblLname.Visible = true;
                txtLname.Visible = true;
                lblEmail.Visible = true;
                txtEmail.Visible = true;
                lblSchool.Visible = true;
                cmbSchool.Visible = true;
                lblExtra1.Text = "Age";
                lblExtra1.Visible = true;
                txtExtra1.Visible = true;
                lblExtra2.Text = "Grade";
                lblExtra2.Visible = true;
                txtExtra2.Visible = true;
                lblExtra3.Text = "Governorate / Street";
                lblExtra3.Visible = true;
                txtExtra3.Visible = true;
            }
            else if (role == "Teacher")
            {
                lblFname.Text = "First Name";
                lblLname.Visible = true;
                txtLname.Visible = true;
                lblEmail.Visible = true;
                txtEmail.Visible = true;
                lblSchool.Visible = true;
                cmbSchool.Visible = true;
                lblExtra1.Text = "Subject";
                lblExtra1.Visible = true;
                txtExtra1.Visible = true;
                lblExtra2.Visible = false;
                txtExtra2.Visible = false;
                lblExtra3.Visible = false;
                txtExtra3.Visible = false;
            }
            else if (role == "Judge")
            {
                lblFname.Text = "First Name";
                lblLname.Visible = true;
                txtLname.Visible = true;
                lblEmail.Visible = true;
                txtEmail.Visible = true;
                lblSchool.Visible = false;
                cmbSchool.Visible = false;
                lblExtra1.Text = "Field";
                lblExtra1.Visible = true;
                txtExtra1.Visible = true;
                lblExtra2.Text = "Degree";
                lblExtra2.Visible = true;
                txtExtra2.Visible = true;
                lblExtra3.Visible = false;
                txtExtra3.Visible = false;
            }
            else if (role == "Organizer")
            {
                lblFname.Text = "Full Name";
                lblLname.Visible = false;
                txtLname.Visible = false;
                lblEmail.Visible = false;
                txtEmail.Visible = false;
                lblSchool.Visible = false;
                cmbSchool.Visible = false;
                lblExtra1.Text = "Role Title";
                lblExtra1.Visible = true;
                txtExtra1.Visible = true;
                lblExtra2.Text = "Organization";
                lblExtra2.Visible = true;
                txtExtra2.Visible = true;
                lblExtra3.Visible = false;
                txtExtra3.Visible = false;
            }
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            string role = cmbRole.SelectedItem != null ? cmbRole.SelectedItem.ToString() : "Student";
            string fname = txtFname.Text.Trim();
            string lname = txtLname.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string extra1 = txtExtra1.Text.Trim();
            string extra2 = txtExtra2.Text.Trim();
            string extra3 = txtExtra3.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(fname) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all required fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.",
                    "Password Mismatch",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int generatedId = -1;

            if (role == "Student")
            {
                if (string.IsNullOrEmpty(lname) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(extra1))
                {
                    MessageBox.Show("Please fill in Last Name, Email, and Age.",
                        "Missing Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(extra1, out int age) || age < 7 || age > 20)
                {
                    MessageBox.Show("Age must be a number between 7 and 20.",
                        "Invalid Age",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (controllerObj.IsStudentEmailTaken(email))
                {
                    MessageBox.Show("A student with this Email already exists.",
                        "Duplicate Account",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string schoolCeeb = cmbSchool.SelectedValue != null ? cmbSchool.SelectedValue.ToString() : controllerObj.GetDefaultSchoolCEEB();
                string governorate = extra3;
                string street = "";
                if (extra3.Contains("/"))
                {
                    string[] parts = extra3.Split(new[] { '/' }, 2);
                    governorate = parts[0].Trim();
                    street = parts[1].Trim();
                }

                generatedId = controllerObj.RegisterStudent(
                    fname,
                    lname,
                    age.ToString(),
                    email,
                    phone,
                    extra2,
                    governorate,
                    street,
                    schoolCeeb,
                    password);
            }
            else if (role == "Teacher")
            {
                if (string.IsNullOrEmpty(lname) || string.IsNullOrEmpty(email))
                {
                    MessageBox.Show("Please fill in Last Name and Email.",
                        "Missing Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (controllerObj.IsTeacherEmailTaken(email))
                {
                    MessageBox.Show("A teacher with this Email already exists.",
                        "Duplicate Account",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string schoolCeeb = cmbSchool.SelectedValue != null ? cmbSchool.SelectedValue.ToString() : controllerObj.GetDefaultSchoolCEEB();
                generatedId = controllerObj.RegisterTeacher(fname, lname, email, phone, extra1, schoolCeeb, password);
            }
            else if (role == "Judge")
            {
                if (string.IsNullOrEmpty(lname) || string.IsNullOrEmpty(email))
                {
                    MessageBox.Show("Please fill in Last Name and Email.",
                        "Missing Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (controllerObj.IsJudgeEmailTaken(email))
                {
                    MessageBox.Show("A judge with this Email already exists.",
                        "Duplicate Account",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                generatedId = controllerObj.RegisterJudge(fname, lname, email, phone, extra1, extra2, password);
            }
            else if (role == "Organizer")
            {
                generatedId = controllerObj.RegisterOrganizer(fname, phone, extra1, extra2, password);
            }

            if (generatedId > 0)
            {
                string idMessage = role == "Organizer"
                    ? "Account created successfully! Your Organizer ID is: " + generatedId + " (use this ID to log in)."
                    : "Account created successfully! Your " + role + " ID is: " + generatedId + ".";

                MessageBox.Show(idMessage,
                    "Sign Up Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Login login = new Login();
                login.Show();
                this.Hide();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            Guest guest = new Guest();
            guest.Show();
            this.Hide();
        }

        private void Signup_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
