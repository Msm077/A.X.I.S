using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using DBapplication;

namespace A.X.I.S
{
    public partial class Login : Form
    {
        private readonly Controller controller = new Controller();

        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Check empty fields
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter your username and password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            AuthResult user = controller.Authenticate(username, password);
            if (user == null)
            {
                MessageBox.Show("Incorrect email/name or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtPassword.Clear();
                return;
            }

            OpenPortal(user);
        }

        private void OpenPortal(AuthResult user)
        {
            Form next;
            switch (user.Role)
            {
                case "Judge":
                    next = new Judge(user.Id);
                    break;

                case "Organizer":
                    next = new Organizer();
                    break;

                case "Admin":
                    next = new Admin(user.Id);
                    break;

                case "Student":
                    next = new Students(user.Id);
                    break;
                case "Teacher":
                    MessageBox.Show("Welcome! The " + user.Role + " portal is coming soon.",
                        "A.X.I.S",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;

                default:
                    return;
            }

            next.FormClosed += (s, args) => Application.Exit();
            next.Show();
            this.Hide();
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
    }

}
