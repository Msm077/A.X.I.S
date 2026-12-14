namespace A.X.I.S
{
    partial class Admin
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.grpAdd = new System.Windows.Forms.GroupBox();
            this.lblNewName = new System.Windows.Forms.Label();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.lblConfirmNew = new System.Windows.Forms.Label();
            this.txtNewName = new System.Windows.Forms.TextBox();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.txtConfirmNew = new System.Windows.Forms.TextBox();
            this.btnAddAdmin = new System.Windows.Forms.Button();
            this.grpPassword = new System.Windows.Forms.GroupBox();
            this.lblOldPassword = new System.Windows.Forms.Label();
            this.lblChangeNew = new System.Windows.Forms.Label();
            this.lblChangeConfirm = new System.Windows.Forms.Label();
            this.txtOldPassword = new System.Windows.Forms.TextBox();
            this.txtChangeNew = new System.Windows.Forms.TextBox();
            this.txtChangeConfirm = new System.Windows.Forms.TextBox();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.grpAdd.SuspendLayout();
            this.grpPassword.SuspendLayout();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnManageData = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.labelTitle.AutoSize = true;
            this.labelTitle.Location = new System.Drawing.Point(20, 15);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Text = "Admin Panel";
            // 
            // grpAdd
            // 
            this.grpAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpAdd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.grpAdd.Controls.Add(this.lblNewName);
            this.grpAdd.Controls.Add(this.lblNewPassword);
            this.grpAdd.Controls.Add(this.lblConfirmNew);
            this.grpAdd.Controls.Add(this.txtNewName);
            this.grpAdd.Controls.Add(this.txtNewPassword);
            this.grpAdd.Controls.Add(this.txtConfirmNew);
            this.grpAdd.Controls.Add(this.btnAddAdmin);
            this.grpAdd.Location = new System.Drawing.Point(20, 60);
            this.grpAdd.Name = "grpAdd";
            this.grpAdd.Size = new System.Drawing.Size(460, 180);
            this.grpAdd.TabIndex = 0;
            this.grpAdd.TabStop = false;
            this.grpAdd.Text = "Add New Admin";
            // 
            // lblNewName
            // 
            this.lblNewName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNewName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblNewName.AutoSize = true;
            this.lblNewName.Location = new System.Drawing.Point(15, 35);
            this.lblNewName.Name = "lblNewName";
            this.lblNewName.Text = "Name";
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Location = new System.Drawing.Point(15, 70);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Text = "Password";
            // 
            // lblConfirmNew
            // 
            this.lblConfirmNew.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblConfirmNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblConfirmNew.AutoSize = true;
            this.lblConfirmNew.Location = new System.Drawing.Point(15, 105);
            this.lblConfirmNew.Name = "lblConfirmNew";
            this.lblConfirmNew.Text = "Confirm Password";
            // 
            // txtNewName
            // 
            this.txtNewName.BackColor = System.Drawing.Color.White;
            this.txtNewName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNewName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.txtNewName.Location = new System.Drawing.Point(150, 32);
            this.txtNewName.Name = "txtNewName";
            this.txtNewName.Size = new System.Drawing.Size(280, 22);
            this.txtNewName.TabIndex = 0;
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.BackColor = System.Drawing.Color.White;
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.txtNewPassword.Location = new System.Drawing.Point(150, 67);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(280, 22);
            this.txtNewPassword.TabIndex = 1;
            this.txtNewPassword.UseSystemPasswordChar = true;
            // 
            // txtConfirmNew
            // 
            this.txtConfirmNew.BackColor = System.Drawing.Color.White;
            this.txtConfirmNew.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtConfirmNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.txtConfirmNew.Location = new System.Drawing.Point(150, 102);
            this.txtConfirmNew.Name = "txtConfirmNew";
            this.txtConfirmNew.Size = new System.Drawing.Size(280, 22);
            this.txtConfirmNew.TabIndex = 2;
            this.txtConfirmNew.UseSystemPasswordChar = true;
            // 
            // btnAddAdmin
            // 
            this.btnAddAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnAddAdmin.FlatAppearance.BorderSize = 0;
            this.btnAddAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAdmin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddAdmin.ForeColor = System.Drawing.Color.White;
            this.btnAddAdmin.UseVisualStyleBackColor = false;
            this.btnAddAdmin.Location = new System.Drawing.Point(150, 137);
            this.btnAddAdmin.Name = "btnAddAdmin";
            this.btnAddAdmin.Size = new System.Drawing.Size(120, 30);
            this.btnAddAdmin.TabIndex = 3;
            this.btnAddAdmin.Text = "Add Admin";
            this.btnAddAdmin.Click += new System.EventHandler(this.btnAddAdmin_Click);
            // 
            // grpPassword
            // 
            this.grpPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.grpPassword.Controls.Add(this.lblOldPassword);
            this.grpPassword.Controls.Add(this.lblChangeNew);
            this.grpPassword.Controls.Add(this.lblChangeConfirm);
            this.grpPassword.Controls.Add(this.txtOldPassword);
            this.grpPassword.Controls.Add(this.txtChangeNew);
            this.grpPassword.Controls.Add(this.txtChangeConfirm);
            this.grpPassword.Controls.Add(this.btnChangePassword);
            this.grpPassword.Location = new System.Drawing.Point(20, 255);
            this.grpPassword.Name = "grpPassword";
            this.grpPassword.Size = new System.Drawing.Size(460, 180);
            this.grpPassword.TabIndex = 1;
            this.grpPassword.TabStop = false;
            this.grpPassword.Text = "Change My Password";
            // 
            // lblOldPassword
            // 
            this.lblOldPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOldPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblOldPassword.AutoSize = true;
            this.lblOldPassword.Location = new System.Drawing.Point(15, 35);
            this.lblOldPassword.Name = "lblOldPassword";
            this.lblOldPassword.Text = "Current Password";
            // 
            // lblChangeNew
            // 
            this.lblChangeNew.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChangeNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblChangeNew.AutoSize = true;
            this.lblChangeNew.Location = new System.Drawing.Point(15, 70);
            this.lblChangeNew.Name = "lblChangeNew";
            this.lblChangeNew.Text = "New Password";
            // 
            // lblChangeConfirm
            // 
            this.lblChangeConfirm.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChangeConfirm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.lblChangeConfirm.AutoSize = true;
            this.lblChangeConfirm.Location = new System.Drawing.Point(15, 105);
            this.lblChangeConfirm.Name = "lblChangeConfirm";
            this.lblChangeConfirm.Text = "Confirm New Password";
            // 
            // txtOldPassword
            // 
            this.txtOldPassword.BackColor = System.Drawing.Color.White;
            this.txtOldPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtOldPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.txtOldPassword.Location = new System.Drawing.Point(150, 32);
            this.txtOldPassword.Name = "txtOldPassword";
            this.txtOldPassword.Size = new System.Drawing.Size(280, 22);
            this.txtOldPassword.TabIndex = 0;
            this.txtOldPassword.UseSystemPasswordChar = true;
            // 
            // txtChangeNew
            // 
            this.txtChangeNew.BackColor = System.Drawing.Color.White;
            this.txtChangeNew.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtChangeNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.txtChangeNew.Location = new System.Drawing.Point(150, 67);
            this.txtChangeNew.Name = "txtChangeNew";
            this.txtChangeNew.Size = new System.Drawing.Size(280, 22);
            this.txtChangeNew.TabIndex = 1;
            this.txtChangeNew.UseSystemPasswordChar = true;
            // 
            // txtChangeConfirm
            // 
            this.txtChangeConfirm.BackColor = System.Drawing.Color.White;
            this.txtChangeConfirm.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtChangeConfirm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.txtChangeConfirm.Location = new System.Drawing.Point(150, 102);
            this.txtChangeConfirm.Name = "txtChangeConfirm";
            this.txtChangeConfirm.Size = new System.Drawing.Size(280, 22);
            this.txtChangeConfirm.TabIndex = 2;
            this.txtChangeConfirm.UseSystemPasswordChar = true;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnChangePassword.FlatAppearance.BorderSize = 0;
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Location = new System.Drawing.Point(150, 137);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(120, 30);
            this.btnChangePassword.TabIndex = 3;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(190)))), ((int)(((byte)(220)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(120)))));
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Location = new System.Drawing.Point(388, 8);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 32);
            this.btnLogout.TabIndex = 99;
            this.btnLogout.Text = "Log out";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            //
            // btnManageData
            //
            this.btnManageData.Location = new System.Drawing.Point(20, 450);
            this.btnManageData.Name = "btnManageData";
            this.btnManageData.Size = new System.Drawing.Size(220, 40);
            this.btnManageData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnManageData.FlatAppearance.BorderSize = 0;
            this.btnManageData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageData.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnManageData.ForeColor = System.Drawing.Color.White;
            this.btnManageData.Text = "Manage Data";
            this.btnManageData.UseVisualStyleBackColor = false;
            this.btnManageData.Click += new System.EventHandler(this.btnManageData_Click);
            this.btnManageData.TabIndex = 2;
            //
            // btnReports
            //
            this.btnReports.Location = new System.Drawing.Point(260, 450);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(220, 40);
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Text = "Statistics Reports";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            this.btnReports.TabIndex = 3;
            // 
            // Admin
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "A.X.I.S | Admin";
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 505);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.grpAdd);
            this.Controls.Add(this.grpPassword);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnManageData);
            this.Controls.Add(this.btnReports);
            this.Name = "Admin";
            this.grpAdd.ResumeLayout(false);
            this.grpAdd.PerformLayout();
            this.grpPassword.ResumeLayout(false);
            this.grpPassword.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.GroupBox grpAdd;
        private System.Windows.Forms.Label lblNewName;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.Label lblConfirmNew;
        private System.Windows.Forms.TextBox txtNewName;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.TextBox txtConfirmNew;
        private System.Windows.Forms.Button btnAddAdmin;
        private System.Windows.Forms.GroupBox grpPassword;
        private System.Windows.Forms.Label lblOldPassword;
        private System.Windows.Forms.Label lblChangeNew;
        private System.Windows.Forms.Label lblChangeConfirm;
        private System.Windows.Forms.TextBox txtOldPassword;
        private System.Windows.Forms.TextBox txtChangeNew;
        private System.Windows.Forms.TextBox txtChangeConfirm;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnManageData;
        private System.Windows.Forms.Button btnReports;
    }
}
