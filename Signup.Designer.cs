using System.Drawing;

namespace A.X.I.S
{
    partial class Signup
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.cmbSchool = new System.Windows.Forms.ComboBox();
            this.txtFname = new System.Windows.Forms.TextBox();
            this.txtLname = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtExtra1 = new System.Windows.Forms.TextBox();
            this.txtExtra2 = new System.Windows.Forms.TextBox();
            this.txtExtra3 = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblFname = new System.Windows.Forms.Label();
            this.lblLname = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblSchool = new System.Windows.Forms.Label();
            this.lblExtra1 = new System.Windows.Forms.Label();
            this.lblExtra2 = new System.Windows.Forms.Label();
            this.lblExtra3 = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.btnSignup = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnGuest = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.labelTitle.Location = new System.Drawing.Point(150, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(600, 45);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Create Your A.X.I.S Account";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblRole.Location = new System.Drawing.Point(100, 80);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(102, 23);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Account Role";

            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbRole.Items.AddRange(new object[] {
            "Student",
            "Teacher",
            "Judge",
            "Organizer"});
            this.cmbRole.Location = new System.Drawing.Point(100, 108);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(700, 31);
            this.cmbRole.TabIndex = 2;

            this.lblFname.AutoSize = true;
            this.lblFname.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblFname.Location = new System.Drawing.Point(100, 155);
            this.lblFname.Name = "lblFname";
            this.lblFname.Size = new System.Drawing.Size(92, 23);
            this.lblFname.TabIndex = 3;
            this.lblFname.Text = "First Name";

            this.txtFname.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFname.Location = new System.Drawing.Point(100, 183);
            this.txtFname.Name = "txtFname";
            this.txtFname.Size = new System.Drawing.Size(320, 30);
            this.txtFname.TabIndex = 4;

            this.lblLname.AutoSize = true;
            this.lblLname.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblLname.Location = new System.Drawing.Point(480, 155);
            this.lblLname.Name = "lblLname";
            this.lblLname.Size = new System.Drawing.Size(91, 23);
            this.lblLname.TabIndex = 5;
            this.lblLname.Text = "Last Name";

            this.txtLname.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLname.Location = new System.Drawing.Point(480, 183);
            this.txtLname.Name = "txtLname";
            this.txtLname.Size = new System.Drawing.Size(320, 30);
            this.txtLname.TabIndex = 6;

            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblEmail.Location = new System.Drawing.Point(100, 230);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(51, 23);
            this.lblEmail.TabIndex = 7;
            this.lblEmail.Text = "Email";

            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(100, 258);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(320, 30);
            this.txtEmail.TabIndex = 8;

            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblPhone.Location = new System.Drawing.Point(480, 230);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(127, 23);
            this.lblPhone.TabIndex = 9;
            this.lblPhone.Text = "Phone Number";

            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPhone.Location = new System.Drawing.Point(480, 258);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(320, 30);
            this.txtPhone.TabIndex = 10;

            this.lblSchool.AutoSize = true;
            this.lblSchool.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSchool.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblSchool.Location = new System.Drawing.Point(100, 305);
            this.lblSchool.Name = "lblSchool";
            this.lblSchool.Size = new System.Drawing.Size(61, 23);
            this.lblSchool.TabIndex = 11;
            this.lblSchool.Text = "School";

            this.cmbSchool.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSchool.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSchool.Location = new System.Drawing.Point(100, 333);
            this.cmbSchool.Name = "cmbSchool";
            this.cmbSchool.Size = new System.Drawing.Size(320, 31);
            this.cmbSchool.TabIndex = 12;

            this.lblExtra1.AutoSize = true;
            this.lblExtra1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblExtra1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblExtra1.Location = new System.Drawing.Point(480, 305);
            this.lblExtra1.Name = "lblExtra1";
            this.lblExtra1.Size = new System.Drawing.Size(40, 23);
            this.lblExtra1.TabIndex = 13;
            this.lblExtra1.Text = "Age";

            this.txtExtra1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtExtra1.Location = new System.Drawing.Point(480, 333);
            this.txtExtra1.Name = "txtExtra1";
            this.txtExtra1.Size = new System.Drawing.Size(320, 30);
            this.txtExtra1.TabIndex = 14;

            this.lblExtra2.AutoSize = true;
            this.lblExtra2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblExtra2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblExtra2.Location = new System.Drawing.Point(100, 380);
            this.lblExtra2.Name = "lblExtra2";
            this.lblExtra2.Size = new System.Drawing.Size(56, 23);
            this.lblExtra2.TabIndex = 15;
            this.lblExtra2.Text = "Grade";

            this.txtExtra2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtExtra2.Location = new System.Drawing.Point(100, 408);
            this.txtExtra2.Name = "txtExtra2";
            this.txtExtra2.Size = new System.Drawing.Size(320, 30);
            this.txtExtra2.TabIndex = 16;

            this.lblExtra3.AutoSize = true;
            this.lblExtra3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblExtra3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblExtra3.Location = new System.Drawing.Point(480, 380);
            this.lblExtra3.Name = "lblExtra3";
            this.lblExtra3.Size = new System.Drawing.Size(105, 23);
            this.lblExtra3.TabIndex = 17;
            this.lblExtra3.Text = "Governorate";

            this.txtExtra3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtExtra3.Location = new System.Drawing.Point(480, 408);
            this.txtExtra3.Name = "txtExtra3";
            this.txtExtra3.Size = new System.Drawing.Size(320, 30);
            this.txtExtra3.TabIndex = 18;

            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblPassword.Location = new System.Drawing.Point(100, 455);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(80, 23);
            this.lblPassword.TabIndex = 19;
            this.lblPassword.Text = "Password";

            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.Location = new System.Drawing.Point(100, 483);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(320, 30);
            this.txtPassword.TabIndex = 20;
            this.txtPassword.UseSystemPasswordChar = true;

            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblConfirmPassword.Location = new System.Drawing.Point(480, 455);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(146, 23);
            this.lblConfirmPassword.TabIndex = 21;
            this.lblConfirmPassword.Text = "Confirm Password";

            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(480, 483);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(320, 30);
            this.txtConfirmPassword.TabIndex = 22;
            this.txtConfirmPassword.UseSystemPasswordChar = true;

            this.btnSignup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnSignup.FlatAppearance.BorderSize = 0;
            this.btnSignup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignup.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSignup.ForeColor = System.Drawing.Color.White;
            this.btnSignup.Location = new System.Drawing.Point(325, 545);
            this.btnSignup.Name = "btnSignup";
            this.btnSignup.Size = new System.Drawing.Size(250, 42);
            this.btnSignup.TabIndex = 23;
            this.btnSignup.Text = "CREATE ACCOUNT";
            this.btnSignup.UseVisualStyleBackColor = false;

            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.btnLogin.Location = new System.Drawing.Point(480, 610);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(320, 35);
            this.btnLogin.TabIndex = 24;
            this.btnLogin.Text = "Already have an account? Log in";

            this.btnGuest.BackColor = System.Drawing.Color.White;
            this.btnGuest.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(190)))), ((int)(((byte)(220)))));
            this.btnGuest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuest.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGuest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.btnGuest.Location = new System.Drawing.Point(100, 610);
            this.btnGuest.Name = "btnGuest";
            this.btnGuest.Size = new System.Drawing.Size(220, 35);
            this.btnGuest.TabIndex = 25;
            this.btnGuest.Text = "Continue as Guest";
            this.btnGuest.UseVisualStyleBackColor = false;

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(900, 680);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.lblFname);
            this.Controls.Add(this.txtFname);
            this.Controls.Add(this.lblLname);
            this.Controls.Add(this.txtLname);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblSchool);
            this.Controls.Add(this.cmbSchool);
            this.Controls.Add(this.lblExtra1);
            this.Controls.Add(this.txtExtra1);
            this.Controls.Add(this.lblExtra2);
            this.Controls.Add(this.txtExtra2);
            this.Controls.Add(this.lblExtra3);
            this.Controls.Add(this.txtExtra3);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblConfirmPassword);
            this.Controls.Add(this.txtConfirmPassword);
            this.Controls.Add(this.btnSignup);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnGuest);
            this.Name = "Signup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "A.X.I.S | Sign Up";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.ComboBox cmbSchool;
        private System.Windows.Forms.TextBox txtFname;
        private System.Windows.Forms.TextBox txtLname;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtExtra1;
        private System.Windows.Forms.TextBox txtExtra2;
        private System.Windows.Forms.TextBox txtExtra3;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblFname;
        private System.Windows.Forms.Label lblLname;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblSchool;
        private System.Windows.Forms.Label lblExtra1;
        private System.Windows.Forms.Label lblExtra2;
        private System.Windows.Forms.Label lblExtra3;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Button btnSignup;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnGuest;
    }
}
