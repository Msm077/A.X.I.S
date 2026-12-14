using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using DBapplication;


namespace A.X.I.S
{
    public partial class Create_Team : Form
    {
        private readonly Controller controller = new Controller();
        private readonly int leaderSid;      // the logged-in student
        private bool canCreate;

        private readonly TextBox[] memberBoxes;
        private readonly Label[] statusLabels;

        // The student found for each box (null = empty or invalid).
        private readonly int?[] memberIds = new int?[4];

        public Create_Team(int loggedInSid)
        {
            InitializeComponent();
            leaderSid = loggedInSid;
            memberBoxes = new[] { txtMember1, txtMember2, txtMember3, txtMember4 };
            statusLabels = new[] { lblStatus1, lblStatus2, lblStatus3, lblStatus4 };
            FormClosed += (s, e) => controller.TerminateConnection();
        }

        private void Create_Team_Load(object sender, EventArgs e)
        {
            btnCreate.Enabled = false;

            DataTable student = controller.GetStudent(leaderSid);
            if (student == null || student.Rows.Count == 0)
            {
                ShowWarning("Your student account was not found.");
                return;
            }

            lblLeader.Text = "Team leader: " + student.Rows[0]["Fname"] + " " + student.Rows[0]["Lname"];

            // GetTeamIdOfStudent returns 0 when the student has no team
            if (controller.GetTeamIdOfStudent(leaderSid) != 0)
            {
                ShowWarning("You are already in a team, so you cannot create a new one.");
                return;
            }

            canCreate = true;
            btnCreate.Enabled = true;
        }

        private void MemberBox_Leave(object sender, EventArgs e)
        {
            if (!canCreate) return;

            try
            {
                CheckMember(Array.IndexOf(memberBoxes, (TextBox)sender));
            }
            catch (SqlException ex)
            {
                ShowWarning("Could not check this student.\n" + ex.Message);
            }
        }

        // Checks one box and writes the result under it. An empty box is valid.
        private bool CheckMember(int index)
        {
            string text = memberBoxes[index].Text.Trim();
            statusLabels[index].Text = "";
            memberIds[index] = null;

            if (text.Length == 0) return true;

            DataTable dt = controller.FindStudentByNameOrEmail(leaderSid, text);

            // Some DBManager classes return null when there are no rows
            if (dt == null || dt.Rows.Count == 0)
                return SetStatus(index, "No student found in your school.", false);

            if (dt.Rows.Count > 1)
                return SetStatus(index, "More than one match. Enter the email.", false);

            DataRow row = dt.Rows[0];
            int sid = Convert.ToInt32(row["SID"]);

            if (sid == leaderSid)
                return SetStatus(index, "You are already the leader.", false);

            if (Array.IndexOf(memberIds, (int?)sid) >= 0)
                return SetStatus(index, "This student is entered twice.", false);

            if (row["Team_ID"] != DBNull.Value)
                return SetStatus(index, "Already in a team.", false);

            memberIds[index] = sid;
            return SetStatus(index, row["Fname"] + " " + row["Lname"] + " - available", true);
        }

        private bool SetStatus(int index, string message, bool ok)
        {
            statusLabels[index].Text = message;
            statusLabels[index].ForeColor = ok ? Color.Green : Color.Firebrick;
            return ok;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                List<int> members = new List<int>();
                bool allValid = true;
                Array.Clear(memberIds, 0, memberIds.Length);

                for (int i = 0; i < memberBoxes.Length; i++)
                {
                    if (!CheckMember(i))
                        allValid = false;
                    else if (memberIds[i].HasValue)
                        members.Add(memberIds[i].Value);
                }

                if (!allValid)
                {
                    ShowWarning("Fix the members marked in red.");
                    return;
                }
                if (members.Count == 0)
                {
                    ShowWarning("Add at least one team member.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtProjectName.Text) ||
                    string.IsNullOrWhiteSpace(txtField.Text) ||
                    cmbType.SelectedIndex < 0 ||
                    string.IsNullOrWhiteSpace(txtDescription.Text))
                {
                    ShowWarning("Fill in the project name, field, type and description.");
                    return;
                }

                int teamId = controller.CreateTeam(
                    leaderSid,
                    members,
                    txtNotes.Text,
                    txtProjectName.Text,
                    txtField.Text,
                    cmbType.SelectedItem.ToString(),
                    txtDescription.Text);

                if (teamId == 0)
                {
                    ShowWarning("The team was not saved. Check the members and try again.");
                    return;
                }

                MessageBox.Show("Team " + teamId + " was created. You are the team leader.",
                    "Create team", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (SqlException ex)
            {
                ShowWarning("The team was not saved.\n" + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Create team", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
