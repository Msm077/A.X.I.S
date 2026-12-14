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

namespace A.X.I.S
{
    public partial class Judge : Form
    {
        private int judgeId;
        Controller controllerObj = new Controller();
        public Judge(int jId)
        {
            InitializeComponent();
            judgeId = jId;
        }

        private void Judge_Load(object sender, EventArgs e)
        {
            DataTable dt = controllerObj.GetJudgeProjects(judgeId);
            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "Project Name";
            comboBox1.ValueMember = "Project ID";     
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataTable dt = controllerObj.GetFullSchedule();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = dt;
            dataGridView1.Visible = true;
            dataGridView1.Refresh();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataTable dt = controllerObj.GetJudgeProjects(judgeId);
            if (dt == null || dt.Rows.Count == 0)
            {
                dataGridView1.DataSource = null;
                MessageBox.Show("No records found.");
                return;
            }
            dataGridView1.Columns["Project ID"].Visible = false;
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = dt;
            if (dataGridView1.Columns["Project ID"] != null)
                dataGridView1.Columns["Project ID"].Visible = false;
            dataGridView1.Visible = true;
            dataGridView1.Refresh();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            DataTable dt = controllerObj.GetJudgeTeams(judgeId);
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


        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a project from the table first.");
                return;
            }

            int selectedPid = Convert.ToInt32(comboBox1.SelectedValue);
            int qty;
            if (!int.TryParse(textBox5.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Grade must be a positive whole number between 0 : 100");
                return;
            }
            int grade = Convert.ToInt32(textBox5.Text);
            int rank;
            if (grade >= 90) rank = 1;
            else if (grade >= 85) rank = 2;
            else if (grade >= 80) rank = 3;
            else rank = 4;


            int result = controllerObj.UpdateJudgeEvaluation(judgeId, selectedPid, grade, textBox6.Text, rank);

            if (result > 0)
            {
                MessageBox.Show("Evaluation saved successfully!");
                textBox5.Clear();
                textBox6.Clear();

            }
            else
            {
                MessageBox.Show("Error saving evaluation.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            bool hasInfoToUpdate = (!string.IsNullOrWhiteSpace(textBox7.Text) || !string.IsNullOrWhiteSpace(textBox8.Text) ||
                                   !string.IsNullOrWhiteSpace(textBox1.Text) || !string.IsNullOrWhiteSpace(textBox2.Text) ||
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
                int resInfo = controllerObj.UpdateJudgeInfo(judgeId, textBox7.Text, textBox8.Text, textBox9.Text, textBox1.Text, textBox2.Text);
                if (resInfo <= 0) success = false;
            }

            if (hasPhoneToAdd)
            {
                try
                {
                    int resPhone = controllerObj.AddJudgePhone(judgeId, textBox3.Text);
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
                textBox8.Clear();
                textBox9.Clear();

            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DataTable dt = controllerObj.GetJudgeInfo(judgeId);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = dt;
            dataGridView1.Visible = true;
            dataGridView1.Refresh();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Close();
        }
    }
}
