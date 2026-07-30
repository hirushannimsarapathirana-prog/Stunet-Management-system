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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=Hirushan;Initial Catalog=logindb;Integrated Security=True;Pooling=False;Encrypt=True;TrustServerCertificate=true"); 
            con.Open();
            string Username = txtUsername.Text;
            string Password = txtPassword.Text;
            SqlCommand cnn = new SqlCommand("select Username,Password from logintb where Username = '" + txtUsername.Text + "' and Password = '" + txtPassword.Text +" '",con);   
            SqlDataAdapter adapter = new SqlDataAdapter(cnn);   
            DataTable dt = new DataTable(); 
            adapter.Fill(dt);   
            if (dt.Rows.Count > 0) 
            {
                Main mn = new Main();
                mn.Show();
                MessageBox.Show("Login Succesfull");
                this.Hide();
            }
            else 
            {
                MessageBox.Show("Invalid Username or Password");
                
            }
            con.Close();
            
        }
    }
}
