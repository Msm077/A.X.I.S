using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DBapplication;

namespace A.X.I.S
{
    public partial class Students : Form
    {
        int currentStudentId;
        public Students(int sid)
        {
            InitializeComponent();
            currentStudentId = sid;
            UpdateTeamButtons();
        }
        private void UpdateTeamButtons()
        {
            Controller controller = new Controller();
            bool hasTeam = controller.GetTeamIdOfStudent(currentStudentId) != 0;
            controller.TerminateConnection();

            btnCreateTeam.Visible = !hasTeam;
            btnMyTeam.Visible = hasTeam;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Edit_Stu_info f = new Edit_Stu_info(currentStudentId);
            f.ShowDialog();  
            this.Show();     
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Exhibition_schedule f = new Exhibition_schedule("student", currentStudentId);
            f.ShowDialog();
            this.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Team_panel f = new Team_panel(currentStudentId);
            f.ShowDialog();
            this.Show();
        }

        private void btnCreateTeam_Click(object sender, EventArgs e)
        {
            this.Hide();
            Create_Team f = new Create_Team(currentStudentId);
            f.ShowDialog();
            this.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Close();
        }
    }
}
