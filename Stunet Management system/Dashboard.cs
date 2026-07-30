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

namespace Stunet_Management_system
{
    public partial class Dashboardfrm : Form
    {
        public Dashboardfrm()
        {
            InitializeComponent();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void TeacherID_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            Display();
            Display1();
            Display2();
            Display3();
        }

        private void Display()
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM studenttab",con);
            Int32 count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                COUNT.Text = Convert.ToString(count.ToString());

            }
            else
            {
                COUNT.Text = "0";

            }
            con.Close();
        }
        private void Display1()
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM teachertab", con);
            Int32 count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                COUNT1.Text = Convert.ToString(count.ToString());

            }
            else
            {
                COUNT1.Text = "0";

            }
            con.Close();
        }
        private void Display2()
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM subjecttab", con);
            Int32 count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                COUNT2.Text = Convert.ToString(count.ToString());

            }
            else
            {
                COUNT2.Text = "0";

            }
            con.Close();
        }
        private void Display3()
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM sectab", con);
            Int32 count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                COUNT3.Text = Convert.ToString(count.ToString());

            }
            else
            {
                COUNT3.Text = "0";

            }
            con.Close();
        }
    }
}
