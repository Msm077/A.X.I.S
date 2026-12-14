using DBapplication;
using System;
using System.Data;
using System.Windows.Forms;

namespace A.X.I.S
{
    public partial class Login : Form
    {
        Controller controllerObj;

        public Login()
        {
            InitializeComponent();
            controllerObj = new Controller();
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Login_FormClosing);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter your username/email and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DataTable userTable = controllerObj.AuthenticateUser(username, password);

            if (userTable != null && userTable.Rows.Count > 0)
            {
                string role = userTable.Rows[0]["Role"].ToString();
                string fname = userTable.Rows[0]["Fname"].ToString();

                MessageBox.Show("Welcome back, " + fname + " (" + role + ")!",
                    "A.X.I.S",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (role == "Organizer")
                {
                    Organizer organizer = new Organizer();
                    organizer.Show();
                }
                else
                {
                    Guest guest = new Guest();
                    guest.Show();
                }
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid credentials or account not found.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            Guest guest = new Guest();
            guest.Show();
            this.Hide();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            Signup signup = new Signup();
            signup.Show();
            this.Hide();
        }

        private void Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
