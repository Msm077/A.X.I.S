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
    public partial class Organizer: Form
    {

        Controller controllerObj = new Controller();

        public Organizer()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {
            
        }




        private void button1_Click(object sender, EventArgs e)   
        {
            int result = controllerObj.InsertSchool(textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text, textBox5.Text);
            if (result == 0) MessageBox.Show("Insertion failed");
            else MessageBox.Show("School added");
        }

        private void button2_Click(object sender, EventArgs e)   
        {
            int result = controllerObj.InsertJudge(textBox6.Text, textBox7.Text, textBox8.Text, textBox9.Text);
            if (result == 0) MessageBox.Show("Insertion failed");
            else MessageBox.Show("Judge added");
        }

        private void button3_Click(object sender, EventArgs e)   
        {
            int result = controllerObj.AssignJudge(textBox10.Text, textBox11.Text);
            if (result == 0) MessageBox.Show("Insertion failed");
            else MessageBox.Show("Judge assigned");
        }

        private void button4_Click(object sender, EventArgs e)   
        {
            int result = controllerObj.DeleteAssignment(textBox10.Text, textBox11.Text);
            if (result == 0) MessageBox.Show("Nothing deleted");
            else MessageBox.Show("Deleted");
        }

        private void button5_Click(object sender, EventArgs e)   
        {
            int result = controllerObj.UpdateHallCapacity(textBox12.Text, textBox13.Text, textBox14.Text, textBox15.Text);
            if (result == 0) MessageBox.Show("Update failed");
            else MessageBox.Show("Capacity updated");
        }

        private void button6_Click(object sender, EventArgs e)   
        {
            MessageBox.Show("Number of projects = " + controllerObj.CountProjects());
        }

        private void button7_Click(object sender, EventArgs e)   
        {
            dataGridView1.DataSource = controllerObj.SelectAllJudges();
        }

        private void button8_Click(object sender, EventArgs e)  
        {
            dataGridView1.DataSource = controllerObj.SelectAllHalls();
        }

        private void Organizer_FormClosing(object sender, FormClosingEventArgs e)
        {
            controllerObj.TerminateConnection();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Close();
        }
    }
}
