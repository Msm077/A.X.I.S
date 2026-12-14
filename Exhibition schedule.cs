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
    public partial class Exhibition_schedule : Form
    {
        Controller controllerObj;
        string role;      // "student" or "teacher"
        int userId;       // the student's SID or the teacher's TID

        int collapsedClientWidth;   // form width while the teacher grid is hidden
        int teamsGridWidth;         // the teacher grid's designed width
        bool teamsVisible = false;

        // Students and teachers open the same form; only the role and ID differ
        public Exhibition_schedule(string role, int userId)
        {
            InitializeComponent();
            this.role = role;
            this.userId = userId;
        }

        private void Exhibition_schedule_Load(object sender, EventArgs e)
        {
            controllerObj = new Controller();

            collapsedClientWidth = this.ClientSize.Width;
            teamsGridWidth = dgvTeams.Width;

            // The columns were created in the designer, so don't auto-create more
            dgvSchedule.AutoGenerateColumns = false;
            dgvTeams.AutoGenerateColumns = false;

            // Each role sees only its own button
            btnWhoAreOurJudges.Visible = (role == "student");
            btnShowJudges.Visible = (role == "teacher");

            // The schedule is filled directly when the form opens
            LoadSchedule();
        }

        private void LoadSchedule()
        {
            DataTable dt = controllerObj.GetFullSchedule();

            // ExecuteReader returns null when there are no rows
            if (dt == null)
            {
                dgvSchedule.DataSource = null;
                MessageBox.Show("No exhibition schedule is available yet");
                return;
            }

            dgvSchedule.DataSource = dt;
        }

        // ================= STUDENT: "Who are our judges" =================
        private void btnWhoAreOurJudges_Click(object sender, EventArgs e)
        {
            Label[] labels = { lblJudge1, lblJudge2, lblJudge3 };

            // Reset first, so a second click never shows old data
            foreach (Label l in labels)
            {
                l.Text = "";
                l.Visible = false;
            }

            DataTable dt = controllerObj.GetJudgesOfStudentTeam(userId);

            if (dt == null)
            {
                MessageBox.Show("No judges are assigned to your team yet");
                return;
            }

            // Maximum 3 judges per team = 3 labels
            for (int i = 0; i < dt.Rows.Count && i < 3; i++)
            {
                DataRow r = dt.Rows[i];
                labels[i].Text = "Name: " + r["Fname"] + " " + r["Lname"] + Environment.NewLine
                               + "Field: " + r["Field"] + Environment.NewLine
                               + "Email: " + r["Email"] + Environment.NewLine
                               + "Degree: " + r["Degree"];
                labels[i].Visible = true;
            }
        }

        // ================= TEACHER: "Show judges" =================
        private void btnShowJudges_Click(object sender, EventArgs e)
        {
            if (!teamsVisible)
            {
                DataTable dt = controllerObj.GetTeamsJudgesForTeacher(userId);

                if (dt == null)
                {
                    MessageBox.Show("No teams are under your supervision");
                    return;
                }

                dgvTeams.DataSource = dt;
                ExpandForm();
                btnShowJudges.Text = "Hide judges";
            }
            else
            {
                CollapseForm();
                btnShowJudges.Text = "Show judges";
            }
        }

        // Makes the form bigger to the right and shows the teams grid next to the schedule
        private void ExpandForm()
        {
            Rectangle area = Screen.FromControl(this).WorkingArea;

            dgvTeams.Width = teamsGridWidth;
            int wantedClientWidth = dgvTeams.Left + teamsGridWidth + 12;

            // never make the form wider than the screen
            int borders = this.Width - this.ClientSize.Width;
            int maxClientWidth = area.Width - borders;
            if (wantedClientWidth > maxClientWidth)
            {
                wantedClientWidth = maxClientWidth;
                dgvTeams.Width = wantedClientWidth - dgvTeams.Left - 12;
            }

            this.ClientSize = new Size(wantedClientWidth, this.ClientSize.Height);
            dgvTeams.Visible = true;
            teamsVisible = true;

            // keep the window fully on the screen after growing to the right
            if (this.Right > area.Right)
                this.Left = Math.Max(area.Left, area.Right - this.Width);
        }

        private void CollapseForm()
        {
            dgvTeams.Visible = false;
            this.ClientSize = new Size(collapsedClientWidth, this.ClientSize.Height);
            teamsVisible = false;
        }

        // ================= BACK =================
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();   // returns to the Students / Teachers form
        }
    }
}
   

