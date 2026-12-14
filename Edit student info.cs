using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DBapplication;

namespace A.X.I.S
{
    public partial class Edit_Stu_info : Form
    {
            Controller controllerObj;
            int studentId;

        public Edit_Stu_info(int sid)
        {
            InitializeComponent();
            studentId = sid;
            this.Load += Edit_Stu_info_Load;
        }


        private void Edit_Stu_info_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();
            LoadStudentInfo();
        }

        private void LoadStudentInfo()
        {
            DataTable dt = controllerObj.GetStudent(studentId);

            if (dt == null)
            {
                MessageBox.Show("Student not found");
                this.Close();
                return;
            }

            DataRow r = dt.Rows[0];
            txtFname.Text = r["Fname"].ToString();
            txtLname.Text = r["Lname"].ToString();
            txtAge.Text = r["Age"].ToString();
            txtEmail.Text = r["Email"].ToString();
            txtGrade.Text = r["Grade"].ToString();
            txtGovernorate.Text = r["Governorate"].ToString();
            txtStreet.Text = r["Street"].ToString();
        }
        private void btnEdit_Click(object sender, EventArgs e)
            {
                int age;

               
                if (!ValidateInput(out age)) return;

                
                if (controllerObj.CountEmailUsedByOthers(txtEmail.Text, studentId) > 0)
                {
                    Warn("This email is already used by another student", txtEmail);
                    return;
                }

             
                int result = controllerObj.UpdateStudent(studentId, txtFname.Text, txtLname.Text,
                    age, txtEmail.Text, txtGrade.Text, txtGovernorate.Text, txtStreet.Text);

                if (result == 0)
                {
                    MessageBox.Show("Cannot update your info");
                }
                else
                {
                    MessageBox.Show("Your info was updated successfully!");
                    this.Close();
                }
            }

  
            private bool ValidateInput(out int age)
            {
                age = 0;

                if (txtFname.Text == "")
                    return Warn("First name is required", txtFname);
                if (txtFname.Text.Length > 30)
                    return Warn("First name must be 30 characters or less", txtFname);

                if (txtLname.Text == "")
                    return Warn("Last name is required", txtLname);
                if (txtLname.Text.Length > 30)
                    return Warn("Last name must be 30 characters or less", txtLname);

                if (!int.TryParse(txtAge.Text, out age))
                    return Warn("Age must be a number", txtAge);
                if (age < 7 || age > 20)
                    return Warn("Age must be between 7 and 20", txtAge);

                string email = txtEmail.Text;
                if (email == "")
                    return Warn("Email is required", txtEmail);
                if (email.Length > 100)
                    return Warn("Email must be 100 characters or less", txtEmail);
                if (!IsValidEmail(email))
                    return Warn("Enter a valid email address", txtEmail);

                if (txtGrade.Text == "")
                    return Warn("Grade is required", txtGrade);
                if (txtGrade.Text.Length > 100)
                    return Warn("Grade must be 100 characters or less", txtGrade);

                if (txtGovernorate.Text.Length > 50)
                    return Warn("Governorate must be 50 characters or less", txtGovernorate);
                if (txtStreet.Text.Length > 100)
                    return Warn("Street must be 100 characters or less", txtStreet);

                return true;
            }

            private bool IsValidEmail(string email)
            {
                try
                {
                    MailAddress addr = new MailAddress(email);
                    return addr.Address == email;
                }
                catch
                {
                    return false;
                }
            }

            
            private bool Warn(string message, Control field)
            {
                MessageBox.Show(message);
                field.Focus();
                return false;
            }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();   // back to the Students form
        }

    }
}