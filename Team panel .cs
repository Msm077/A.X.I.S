using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using DBapplication;

namespace A.X.I.S
{
    public partial class Team_panel : Form
    {
        Controller controllerObj;
        int studentId;
        int teamId;
        bool isLeader;
        bool projectExists = false;

        // The Students form passes the logged-in student's SID
        public Team_panel(int studentId)
        {
            InitializeComponent();
            this.studentId = studentId;
        }

        private void Team_panel_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();
            dgvMembers.AutoGenerateColumns = false;   // the columns come from the designer

            teamId = controllerObj.GetTeamIdOfStudent(studentId);
            if (teamId == 0)
            {
                MessageBox.Show("You are not in a team yet");
                this.Close();
                return;
            }

            isLeader = controllerObj.IsLeader(studentId);
            gbLeader.Visible = isLeader;                  // leader tools only for the leader

            lblTeamId.Text = "Team ID: " + teamId;        // team id on the top
            LoadMembers();                                // team mates under it
            LoadProject();                                // project fields (without the description)
        }

        // ================= TEAM MEMBERS =================
        private void LoadMembers()
        {
            dgvMembers.DataSource = controllerObj.GetTeamMembers(teamId);
        }

        // ================= SUPERVISOR =================
        private void btnShowSupervisor_Click(object sender, EventArgs e)
        {
            DataTable dt = controllerObj.GetSupervisor(studentId);

            if (dt == null)
            {
                MessageBox.Show("No supervisor is assigned to your team");
                return;
            }

            DataRow r = dt.Rows[0];

            // one row per phone number -> join them in one line
            string phones = "";
            foreach (DataRow row in dt.Rows)
            {
                if (row["Phone"] != DBNull.Value)
                    phones += (phones == "" ? "" : ", ") + row["Phone"];
            }

            lblSupervisor.Text = "Name: " + r["Fname"] + " " + r["Lname"] + Environment.NewLine
                               + "Email: " + r["Email"] + Environment.NewLine
                               + "Subject: " + r["Subject"] + Environment.NewLine
                               + "School: " + r["SchoolName"] + Environment.NewLine
                               + "Phone: " + (phones == "" ? "-" : phones);
            lblSupervisor.Visible = true;
        }

        // ================= PROJECT =================
        private void LoadProject()
        {
            DataTable dt = controllerObj.GetProjectOfStudent(studentId);
            projectExists = (dt != null);

            txtProjDesc.Text = "";   // the current description is NOT shown

            if (dt == null)
            {
                txtProjName.Text = "";
                txtProjField.Text = "";
                txtProjType.Text = "";
                btnEditProject.Enabled = false;
                gbProject.Text = "Project details - your team has no project yet";
                return;
            }

            DataRow r = dt.Rows[0];
            txtProjName.Text = r["Name"].ToString();
            txtProjField.Text = r["Field"].ToString();
            txtProjType.Text = r["Type"].ToString();
            btnEditProject.Enabled = true;
            gbProject.Text = "Project details";
        }

        private void btnEditProject_Click(object sender, EventArgs e)
        {
            // 1) check the entered data
            if (!ValidateProject()) return;

            // 2) update (the SQL only touches the student's own team project)
            int result = controllerObj.UpdateProject(studentId, txtProjName.Text,
                txtProjField.Text, txtProjType.Text, txtProjDesc.Text);

            if (result == 0)
            {
                MessageBox.Show("Cannot update the project details");
            }
            else
            {
                MessageBox.Show("Project details updated successfully!");
                LoadProject();    // reloads the fields and clears the description box
            }
        }

        private bool ValidateProject()
        {
            if (txtProjName.Text.Trim() == "")
                return Warn("Project name is required", txtProjName);
            if (txtProjName.Text.Trim().Length > 100)
                return Warn("Project name must be 100 characters or less", txtProjName);
            if (txtProjField.Text.Trim().Length > 50)
                return Warn("Field must be 50 characters or less", txtProjField);
            if (txtProjType.Text.Trim().Length > 30)
                return Warn("Type must be 30 characters or less", txtProjType);
            if (txtProjDesc.Text.Trim().Length > 255)
                return Warn("Description must be 255 characters or less", txtProjDesc);

            return true;
        }

        // ================= EVALUATION =================
        private void btnShowEvaluation_Click(object sender, EventArgs e)
        {
            Label[] labels = { lblEval1, lblEval2, lblEval3 };

            // reset first, so a second click never shows old data
            foreach (Label l in labels)
            {
                l.Text = "";
                l.Visible = false;
            }

            DataTable dt = controllerObj.GetEvaluationOfStudentTeam(studentId);

            if (dt == null)
            {
                MessageBox.Show("The evaluation and feedback are not available yet");
                return;
            }

            // maximum 3 judges = 3 labels
            for (int i = 0; i < dt.Rows.Count && i < 3; i++)
            {
                DataRow r = dt.Rows[i];

                string grade = Convert.ToDecimal(r["Grade"]).ToString("0.##");
                string feedback = r["Feedback"].ToString();
                if (feedback == "") feedback = "No feedback";

                labels[i].Text = "Judge: " + r["Fname"] + " " + r["Lname"]
                               + "      Grade: " + grade + " / 100" + Environment.NewLine
                               + "Feedback: " + feedback;
                labels[i].Visible = true;
            }
        }

        // ================= LEADER ONLY =================
        private void btnShowNotes_Click(object sender, EventArgs e)
        {
            string notes = controllerObj.GetTeamNotes(studentId);

            if (notes == null)
            {
                MessageBox.Show("Only the team leader can see the notes");
                return;
            }

            lblNotes.Text = (notes == "") ? "No notes yet" : notes;
            lblNotes.Visible = true;
        }

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            string text = txtAddMember.Text.Trim();
            if (text == "")
            {
                Warn("Enter the student's name or email", txtAddMember);
                return;
            }

            DataTable dt = controllerObj.FindStudentByNameOrEmail(studentId, text);   // same school only

            if (dt == null)
            {
                Warn("No student from your school was found with this name or email", txtAddMember);
                return;
            }
            if (dt.Rows.Count > 1)
            {
                Warn("More than one student has this name. Enter the student's email instead", txtAddMember);
                return;
            }

            DataRow r = dt.Rows[0];
            if (r["Team_ID"] != DBNull.Value)
            {
                MessageBox.Show("This student is already in a team");
                return;
            }

            int newSid = Convert.ToInt32(r["SID"]);
            int result = controllerObj.AddMemberToTeam(studentId, newSid);

            if (result == 0)
            {
                MessageBox.Show("Cannot add this student to your team");
            }
            else
            {
                MessageBox.Show(r["Fname"] + " " + r["Lname"] + " was added to your team");
                txtAddMember.Clear();
                LoadMembers();
            }
        }

        private void btnRemoveMember_Click(object sender, EventArgs e)
        {
            string text = txtRemoveMember.Text.Trim();
            if (text == "")
            {
                Warn("Enter the member's name or email", txtRemoveMember);
                return;
            }

            DataTable dt = controllerObj.FindMemberOfLeaderTeam(studentId, text);

            if (dt == null)
            {
                Warn("No member of your team has this name or email", txtRemoveMember);
                return;
            }
            if (dt.Rows.Count > 1)
            {
                Warn("More than one member has this name. Enter the member's email instead", txtRemoveMember);
                return;
            }

            DataRow r = dt.Rows[0];
            int memberSid = Convert.ToInt32(r["SID"]);

            if (memberSid == studentId)
            {
                MessageBox.Show("The team leader cannot be removed from the team");
                return;
            }

            string fullName = r["Fname"] + " " + r["Lname"];
            DialogResult answer = MessageBox.Show("Remove " + fullName + " from the team?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            int result = controllerObj.RemoveMemberFromTeam(studentId, memberSid);

            if (result == 0)
            {
                MessageBox.Show("Cannot remove this member");
            }
            else
            {
                MessageBox.Show(fullName + " was removed from your team");
                txtRemoveMember.Clear();
                LoadMembers();
            }
        }

        // ================= BACK =================
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();   // returns to the Students form
        }

        // Shows a message, puts the cursor in the bad field, returns false
        private bool Warn(string message, Control field)
        {
            MessageBox.Show(message);
            field.Focus();
            return false;
        }

        private void txtAddMember_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

// ===== How to open it (Students form, "My Team" button) =====
//
// private void btnMyTeam_Click(object sender, EventArgs e)
// {
//     Team_panel f = new Team_panel(currentStudentId);
//     f.ShowDialog();
// }

