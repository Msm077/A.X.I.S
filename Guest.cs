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
    public partial class Guest: Form
    {
        Controller controllerObj = new Controller();
        public Guest()
        {
            InitializeComponent();
        }

        private void Guest_Load(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)   
        {
            dataGridView1.DataSource = controllerObj.SelectAllSchools();
        }

        private void button2_Click(object sender, EventArgs e)   
        {
            dataGridView1.DataSource = controllerObj.SelectAllProjects();
        }

        private void button3_Click(object sender, EventArgs e)   
        {
            dataGridView1.DataSource = controllerObj.SelectProjectsByField(textBox1.Text);
        }

        private void button4_Click(object sender, EventArgs e)   
        {
            dataGridView1.DataSource = controllerObj.SelectSchedule();
        }

        private void button5_Click(object sender, EventArgs e)   
        {
            dataGridView1.DataSource = controllerObj.SelectWinners();
        }

        private void button6_Click(object sender, EventArgs e)   
        {
            dataGridView1.DataSource = controllerObj.SelectResults();
        }

        private void Guest_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Close();
        }
    }
}
