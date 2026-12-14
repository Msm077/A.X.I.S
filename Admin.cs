using DBapplication;
using System;
using System.Windows.Forms;

namespace A.X.I.S
{
    public partial class Admin : Form
    {
        private int adminId;
        Controller controllerObj = new Controller();

        public Admin(int aId)
        {
            InitializeComponent();
            adminId = aId;
            ClientSize = new System.Drawing.Size(500, 505);
            AddPortalButton("Manage Data", 20, () => new ManageData(adminId));
            AddPortalButton("Statistics Reports", 260, () => new Reports());
        }

        private void AddPortalButton(string text, int x, Func<Form> open)
        {
            Button button = new Button
            {
                Text = text, Left = x, Top = 450, Width = 220, Height = 40, FlatStyle = FlatStyle.Flat,
                BackColor = System.Drawing.Color.FromArgb(20, 35, 60), ForeColor = System.Drawing.Color.White
            };
            button.Click += (s, e) => { using (Form f = open()) f.ShowDialog(this); };
            Controls.Add(button);
        }

        private void btnAddAdmin_Click(object sender, EventArgs e)
        {
            string name = txtNewName.Text.Trim();
            string password = txtNewPassword.Text;

            if (name == "" || password == "")
            {
                MessageBox.Show("Please enter a name and a password.");
                return;
            }

            if (password != txtConfirmNew.Text)
            {
                MessageBox.Show("The passwords do not match.");
                return;
            }

            int result = controllerObj.AddAdmin(name, password);
            if (result == 0)
            {
                MessageBox.Show("Could not add the admin. The name may already be taken.");
                return;
            }

            MessageBox.Show("Admin added successfully.");
            txtNewName.Clear();
            txtNewPassword.Clear();
            txtConfirmNew.Clear();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            string oldPassword = txtOldPassword.Text;
            string newPassword = txtChangeNew.Text;

            if (oldPassword == "" || newPassword == "")
            {
                MessageBox.Show("Please fill in all the fields.");
                return;
            }

            if (newPassword != txtChangeConfirm.Text)
            {
                MessageBox.Show("The new passwords do not match.");
                return;
            }

            int result = controllerObj.ChangeAdminPassword(adminId, oldPassword, newPassword);
            if (result == 0)
            {
                MessageBox.Show("Could not change the password. Check your current password.");
                return;
            }

            MessageBox.Show("Password changed successfully.");
            txtOldPassword.Clear();
            txtChangeNew.Clear();
            txtChangeConfirm.Clear();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Nav.Logout(this);
        }
    }
}
