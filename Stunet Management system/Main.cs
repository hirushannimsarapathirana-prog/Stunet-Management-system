using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Stunet_Management_system
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Sectionfrm section = new Sectionfrm();
            section.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Studentfrm student = new Studentfrm();
            student.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            subjectfrm subject = new subjectfrm();
            subject.Show(); 
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Teacherfrm teacher = new Teacherfrm();  
            teacher.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            attendencefrm attendence = new attendencefrm();
            attendence.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Dashboardfrm dashboard = new Dashboardfrm();    
            dashboard.Show();   
        }
    }
}
