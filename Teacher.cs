using DBapplication;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace A.X.I.S
{
    public partial class Teacher : Form
    {
        private int teacherId;
        Controller controllerObj = new Controller();
        public Teacher(int tID)
        {
            InitializeComponent();
            teacherId = tID;
        }

        private void Teacher_Load(object sender, EventArgs e)
        {
            
            DataTable dt = controllerObj.GetUnassignedTeams();
            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "Team_ID";
            comboBox1.ValueMember = "Team_ID";      
        }
        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            bool hasInfoToUpdate = (!string.IsNullOrWhiteSpace(textBox1.Text) || !string.IsNullOrWhiteSpace(textBox3.Text) ||
                                   !string.IsNullOrWhiteSpace(textBox7.Text) || !string.IsNullOrWhiteSpace(textBox2.Text) ||
                                   !string.IsNullOrWhiteSpace(textBox9.Text));

            bool hasPhoneToAdd = !string.IsNullOrWhiteSpace(textBox3.Text);

            if (!hasInfoToUpdate && !hasPhoneToAdd)
            {
                MessageBox.Show("Please enter at least one field or a phone number to update.");
                return;
            }

            bool success = true;

            if (hasInfoToUpdate)
            {
                int resInfo = controllerObj.UpdateTeacherInfo(teacherId, textBox1.Text, textBox2.Text, textBox7.Text, textBox9.Text);
                if (resInfo <= 0) success = false;
            }

            if (hasPhoneToAdd)
            {
                try
                {
                    int resPhone = controllerObj.AddTeacherPhone(teacherId, textBox3.Text);
                    if (resPhone <= 0) success = false;
                }
                catch (Exception)
                {
                    MessageBox.Show("This phone number is already registered for you.");
                    return;
                }
            }

            if (success)
            {
                MessageBox.Show("Updated successfully!");
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox7.Clear();
                textBox9.Clear();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Exhibition_schedule f = new Exhibition_schedule("teacher", teacherId);
            f.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            DataTable dt = controllerObj.GetTeacherTeams(teacherId);
            if (dt == null || dt.Rows.Count == 0)
            {
                dataGridView1.DataSource = null;
                MessageBox.Show("No records found.");
                return;
            }
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = dt;
            dataGridView1.Visible = true;
            dataGridView1.Refresh();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            DataTable dt = controllerObj.GetTeamsProjects(teacherId);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = dt;
            dataGridView1.Visible = true;
            dataGridView1.Refresh();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a team from the table first.");
                return;
            }
            int selectedTID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Team ID"].Value);

            int result = controllerObj.UpdateTeamNotes(teacherId, selectedTID, textBox4.Text);

            if (result > 0)
            {
                MessageBox.Show("Note is added successfully!");
                textBox4.Clear();

            }
            else
            {
                MessageBox.Show("Error adding note.");
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            DataTable dt = controllerObj.GetTeacherInfo(teacherId);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = dt;
            dataGridView1.Visible = true;
            dataGridView1.Refresh();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            DataTable dt = controllerObj.GetTeacherTeamsJudgesInfo(teacherId);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = dt;
            dataGridView1.Visible = true;
            dataGridView1.Refresh();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("No available teams to select.");
                return;
            }

            int selectedTeamId = Convert.ToInt32(comboBox1.SelectedValue);

            try
            {
                int result = controllerObj.AssignTeacherToTeam(selectedTeamId, teacherId);

                if (result > 0)
                {
                    MessageBox.Show("Team added under your supervision successfully!");
                    comboBox1.Refresh();
                }
                else
                {
                    MessageBox.Show("Could not assign this team.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Close();
        }
    }
    }
