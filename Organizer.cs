using DBapplication;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace A.X.I.S
{
    public partial class Organizer : Form
    {
        Controller controllerObj;

        public Organizer()
        {
            InitializeComponent();
            controllerObj = new Controller();

            this.btnAddSchool.Click += new System.EventHandler(this.btnAddSchool_Click);
            this.btnAddTeam.Click += new System.EventHandler(this.btnAddTeam_Click);
            this.btnShowSchools.Click += new System.EventHandler(this.btnShowSchools_Click);
            this.btnShowTeams.Click += new System.EventHandler(this.btnShowTeams_Click);
            this.btnShowStudents.Click += new System.EventHandler(this.btnShowStudents_Click);
            this.btnShowTeachers.Click += new System.EventHandler(this.btnShowTeachers_Click);
            this.btnAddJudge.Click += new System.EventHandler(this.btnAddJudge_Click);
            this.btnAssignJudge.Click += new System.EventHandler(this.btnAssignJudge_Click);
            this.btnRemoveAssignment.Click += new System.EventHandler(this.btnRemoveAssignment_Click);
            this.btnShowJudges.Click += new System.EventHandler(this.btnShowJudges_Click);
            this.btnShowProjects.Click += new System.EventHandler(this.btnShowProjects_Click);
            this.btnShowAssignments.Click += new System.EventHandler(this.btnShowAssignments_Click);
            this.btnAddSponsor.Click += new System.EventHandler(this.btnAddSponsor_Click);
            this.btnAddAward.Click += new System.EventHandler(this.btnAddAward_Click);
            this.btnShowSponsors.Click += new System.EventHandler(this.btnShowSponsors_Click);
            this.btnShowAwards.Click += new System.EventHandler(this.btnShowAwards_Click);
            this.btnShowAwardProjects.Click += new System.EventHandler(this.btnShowAwardProjects_Click);
            this.btnAddHall.Click += new System.EventHandler(this.btnAddHall_Click);
            this.btnUpdateCapacity.Click += new System.EventHandler(this.btnUpdateCapacity_Click);
            this.btnDeleteHall.Click += new System.EventHandler(this.btnDeleteHall_Click);
            this.btnAssignOrganizer.Click += new System.EventHandler(this.btnAssignOrganizer_Click);
            this.btnShowHalls.Click += new System.EventHandler(this.btnShowHalls_Click);
            this.btnShowHallOrganizers.Click += new System.EventHandler(this.btnShowHallOrganizers_Click);
            this.btnAddSchedule.Click += new System.EventHandler(this.btnAddSchedule_Click);
            this.btnDeleteSchedule.Click += new System.EventHandler(this.btnDeleteSchedule_Click);
            this.btnShowSchedule.Click += new System.EventHandler(this.btnShowSchedule_Click);
            this.btnShowScheduleHalls.Click += new System.EventHandler(this.btnShowScheduleHalls_Click);
            this.btnShowScheduleTeams.Click += new System.EventHandler(this.btnShowScheduleTeams_Click);
            this.btnShowScheduleJudges.Click += new System.EventHandler(this.btnShowScheduleJudges_Click);
            this.btnPublishResults.Click += new System.EventHandler(this.btnPublishResults_Click);
            this.btnShowWinners.Click += new System.EventHandler(this.btnShowWinners_Click);
            this.btnSchoolAverages.Click += new System.EventHandler(this.btnSchoolAverages_Click);
            this.btnMostAwarded.Click += new System.EventHandler(this.btnMostAwarded_Click);
            this.btnTeamsPerHall.Click += new System.EventHandler(this.btnTeamsPerHall_Click);
            this.btnCountProjects.Click += new System.EventHandler(this.btnCountProjects_Click);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Organizer_FormClosing);
        }

        private void Warn(string message)
        {
            MessageBox.Show(message,
                "Invalid Input",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private bool IsInt(TextBox box)
        {
            return int.TryParse(box.Text.Trim(), out int value);
        }

        private bool IsAmount(TextBox box, out string amount)
        {
            amount = "";
            if (!decimal.TryParse(box.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value) || value < 0)
            {
                return false;
            }
            amount = value.ToString(CultureInfo.InvariantCulture);
            return true;
        }

        private bool IsEmpty(params TextBox[] boxes)
        {
            foreach (TextBox box in boxes)
            {
                if (box.Text.Trim() == "")
                {
                    return true;
                }
            }
            return false;
        }

        private void btnAddSchool_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtCeeb, txtSchoolName))
            {
                Warn("Please fill in CEEB and School Name.");
                return;
            }

            if (txtCeeb.Text.Trim().Length != 6)
            {
                Warn("CEEB must be exactly 6 characters.");
                return;
            }

            int result = controllerObj.InsertSchool(txtCeeb.Text.Trim(), txtSchoolName.Text.Trim(), txtSchoolType.Text.Trim(), txtSchoolGov.Text.Trim(), txtSchoolAdmin.Text.Trim());
            if (result == 0) MessageBox.Show("Insertion failed");
            else MessageBox.Show("School added");
        }

        private void btnAddTeam_Click(object sender, EventArgs e)
        {
            if (!IsInt(txtLeaderSid) || !IsInt(txtSupervisorTid))
            {
                Warn("Leader SID and Supervisor TID must be numbers.");
                return;
            }

            int teamId = controllerObj.InsertTeam(txtLeaderSid.Text.Trim(), txtSupervisorTid.Text.Trim(), txtTeamNotes.Text.Trim());
            if (teamId > 0) MessageBox.Show("Team added. Team ID is: " + teamId);
            else MessageBox.Show("Insertion failed");
        }

        private void btnShowSchools_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllSchools();
        }

        private void btnShowTeams_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllTeams();
        }

        private void btnShowStudents_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllStudents();
        }

        private void btnShowTeachers_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllTeachers();
        }

        private void btnAddJudge_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtJudgeFname, txtJudgeLname, txtJudgeEmail, txtJudgePassword))
            {
                Warn("Please fill in First Name, Last Name, Email and Password.");
                return;
            }

            if (controllerObj.IsJudgeEmailTaken(txtJudgeEmail.Text.Trim()))
            {
                Warn("A judge with this Email already exists.");
                return;
            }

            int judgeId = controllerObj.RegisterJudge(
                txtJudgeFname.Text.Trim(),
                txtJudgeLname.Text.Trim(),
                txtJudgeEmail.Text.Trim(),
                txtJudgePhone.Text.Trim(),
                txtJudgeField.Text.Trim(),
                txtJudgeDegree.Text.Trim(),
                txtJudgePassword.Text);
            if (judgeId > 0) MessageBox.Show("Judge added. Judge ID is: " + judgeId);
            else MessageBox.Show("Insertion failed");
        }

        private void btnAssignJudge_Click(object sender, EventArgs e)
        {
            if (!IsInt(txtAssignPid) || !IsInt(txtAssignJid))
            {
                Warn("Project ID and Judge ID must be numbers.");
                return;
            }

            int result = controllerObj.AssignJudge(txtAssignPid.Text.Trim(), txtAssignJid.Text.Trim());
            if (result == 0) MessageBox.Show("Insertion failed");
            else MessageBox.Show("Judge assigned");
        }

        private void btnRemoveAssignment_Click(object sender, EventArgs e)
        {
            if (!IsInt(txtAssignPid) || !IsInt(txtAssignJid))
            {
                Warn("Project ID and Judge ID must be numbers.");
                return;
            }

            int result = controllerObj.DeleteAssignment(txtAssignPid.Text.Trim(), txtAssignJid.Text.Trim());
            if (result == 0) MessageBox.Show("Nothing deleted");
            else MessageBox.Show("Deleted");
        }

        private void btnShowJudges_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllJudges();
        }

        private void btnShowProjects_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllProjects();
        }

        private void btnShowAssignments_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllAssignments();
        }

        private void btnAddSponsor_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtSponsorName, txtSponsorEmail))
            {
                Warn("Please fill in Name and Email.");
                return;
            }

            if (!IsAmount(txtSponsorAmount, out string amount))
            {
                Warn("Amount must be a number that is not negative.");
                return;
            }

            int sponsorId = controllerObj.InsertSponsor(
                txtSponsorName.Text.Trim(),
                txtSponsorEmail.Text.Trim(),
                txtSponsorPhone.Text.Trim(),
                txtSponsorType.Text.Trim(),
                amount);
            if (sponsorId > 0) MessageBox.Show("Sponsor added. Sponsor ID is: " + sponsorId);
            else MessageBox.Show("Insertion failed");
        }

        private void btnAddAward_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtAwardName))
            {
                Warn("Please fill in Award Name.");
                return;
            }

            if (!IsAmount(txtAwardValue, out string value))
            {
                Warn("Value must be a number that is not negative.");
                return;
            }

            if (!IsInt(txtAwardPid))
            {
                Warn("Project ID must be a number.");
                return;
            }

            if (txtAwardSponsor.Text.Trim() != "" && !IsInt(txtAwardSponsor))
            {
                Warn("Sponsor ID must be a number.");
                return;
            }

            int result = controllerObj.InsertAward(txtAwardName.Text.Trim(), value, txtAwardPid.Text.Trim(), txtAwardSponsor.Text.Trim());
            if (result == 0) MessageBox.Show("Insertion failed");
            else MessageBox.Show("Award added");
        }

        private void btnShowSponsors_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllSponsors();
        }

        private void btnShowAwards_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllAwards();
        }

        private void btnShowAwardProjects_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllProjects();
        }

        private void btnAddHall_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtBuilding, txtHallNo) || !IsInt(txtFloor) || !IsInt(txtCapacity) || int.Parse(txtCapacity.Text.Trim()) <= 0)
            {
                Warn("Please fill in Building, Floor, Hall No and a Capacity greater than 0.");
                return;
            }

            int result = controllerObj.InsertHall(txtBuilding.Text.Trim(), txtFloor.Text.Trim(), txtHallNo.Text.Trim(), txtCapacity.Text.Trim());
            if (result == 0) MessageBox.Show("Insertion failed");
            else MessageBox.Show("Hall added");
        }

        private void btnUpdateCapacity_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtBuilding, txtHallNo) || !IsInt(txtFloor) || !IsInt(txtCapacity) || int.Parse(txtCapacity.Text.Trim()) <= 0)
            {
                Warn("Please fill in Building, Floor, Hall No and a Capacity greater than 0.");
                return;
            }

            int result = controllerObj.UpdateHallCapacity(txtBuilding.Text.Trim(), txtFloor.Text.Trim(), txtHallNo.Text.Trim(), txtCapacity.Text.Trim());
            if (result == 0) MessageBox.Show("Update failed");
            else MessageBox.Show("Capacity updated");
        }

        private void btnDeleteHall_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtBuilding, txtHallNo) || !IsInt(txtFloor))
            {
                Warn("Please fill in Building, Floor and Hall No.");
                return;
            }

            int result = controllerObj.DeleteHall(txtBuilding.Text.Trim(), txtFloor.Text.Trim(), txtHallNo.Text.Trim());
            if (result == 0) MessageBox.Show("Nothing deleted. The hall may not exist or is still scheduled or assigned.");
            else MessageBox.Show("Deleted");
        }

        private void btnAssignOrganizer_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtBuilding, txtHallNo) || !IsInt(txtFloor) || !IsInt(txtHallOrganizer))
            {
                Warn("Please fill in Building, Floor, Hall No and Organizer ID.");
                return;
            }

            int result = controllerObj.AssignOrganizerToHall(txtBuilding.Text.Trim(), txtFloor.Text.Trim(), txtHallNo.Text.Trim(), txtHallOrganizer.Text.Trim());
            if (result == 0) MessageBox.Show("Insertion failed");
            else MessageBox.Show("Organizer assigned to hall");
        }

        private void btnShowHalls_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllHalls();
        }

        private void btnShowHallOrganizers_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectHallOrganizers();
        }

        private void btnAddSchedule_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtScheduleBuilding, txtScheduleHall, txtScheduleSlot) || !IsInt(txtScheduleTeam) || !IsInt(txtScheduleJudge) || !IsInt(txtScheduleFloor))
            {
                Warn("Please fill in Team ID, Judge ID, Building, Floor, Hall No and Time Slot.");
                return;
            }

            string date = dtpScheduleDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            if (controllerObj.IsScheduleConflict(
                txtScheduleTeam.Text.Trim(),
                txtScheduleJudge.Text.Trim(),
                txtScheduleBuilding.Text.Trim(),
                txtScheduleFloor.Text.Trim(),
                txtScheduleHall.Text.Trim(),
                date,
                txtScheduleSlot.Text.Trim()))
            {
                MessageBox.Show("Schedule conflict: the judge, the team or the hall is already booked at this date and time.",
                    "Schedule Conflict",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int result = controllerObj.InsertSchedule(
                txtScheduleTeam.Text.Trim(),
                txtScheduleJudge.Text.Trim(),
                txtScheduleBuilding.Text.Trim(),
                txtScheduleFloor.Text.Trim(),
                txtScheduleHall.Text.Trim(),
                date,
                txtScheduleSlot.Text.Trim());
            if (result == 0) MessageBox.Show("Insertion failed");
            else MessageBox.Show("Added to schedule");
        }

        private void btnDeleteSchedule_Click(object sender, EventArgs e)
        {
            if (IsEmpty(txtScheduleBuilding, txtScheduleHall) || !IsInt(txtScheduleTeam) || !IsInt(txtScheduleJudge) || !IsInt(txtScheduleFloor))
            {
                Warn("Please fill in Team ID, Judge ID, Building, Floor and Hall No.");
                return;
            }

            int result = controllerObj.DeleteSchedule(
                txtScheduleTeam.Text.Trim(),
                txtScheduleJudge.Text.Trim(),
                txtScheduleBuilding.Text.Trim(),
                txtScheduleFloor.Text.Trim(),
                txtScheduleHall.Text.Trim());
            if (result == 0) MessageBox.Show("Nothing deleted");
            else MessageBox.Show("Deleted");
        }

        private void btnShowSchedule_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectSchedule();
        }

        private void btnShowScheduleHalls_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllHalls();
        }

        private void btnShowScheduleTeams_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllTeams();
        }

        private void btnShowScheduleJudges_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectAllJudges();
        }

        private void btnPublishResults_Click(object sender, EventArgs e)
        {
            DataTable ranking = controllerObj.SelectFinalRanking();
            dataGridView1.DataSource = ranking;
            if (ranking == null) MessageBox.Show("No graded projects yet");
        }

        private void btnShowWinners_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectWinners();
        }

        private void btnSchoolAverages_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectSchoolAverages();
        }

        private void btnMostAwarded_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectMostAwardedSchools();
        }

        private void btnTeamsPerHall_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controllerObj.SelectTeamsPerHall();
        }

        private void btnCountProjects_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Number of projects = " + controllerObj.CountProjects());
        }

        private void Organizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }
    }
}
