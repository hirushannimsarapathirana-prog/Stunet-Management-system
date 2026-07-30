using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Stunet_Management_system
{
    public partial class Studentfrm : Form
    {
        public Studentfrm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "yyyy-MM-dd";
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=Hirushan;Initial Catalog=logindb;Integrated Security=True;Pooling=False;Encrypt=True;TrustServerCertificate=true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("INSERT into studenttab values (@Studentid,@Studentname,@DOB,@Gender,@Phone,@Email)", con);
            sqlCommand.Parameters.AddWithValue("@Studentid", int.Parse(StudenID.Text));
            sqlCommand.Parameters.AddWithValue("@Studentname", (textBox2.Text));
            sqlCommand.Parameters.AddWithValue("@DOB", (dateTimePicker1.Value));
            sqlCommand.Parameters.AddWithValue("@Gender", (textBox4.Text));
            sqlCommand.Parameters.AddWithValue("@Phone", (textBox5.Text));
            sqlCommand.Parameters.AddWithValue("@Email", (textBox6.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Student Details Added Successfully", "save", MessageBoxButtons.OK, MessageBoxIcon.Error);
            StudenID.Text = "";
            textBox2.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            StudenID.Focus();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=Hirushan;Initial Catalog=logindb;Integrated Security=True;Pooling=False;Encrypt=True;TrustServerCertificate=true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Select * from studenttab ", con);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dt = new DataTable();
            dataAdapter.Fill(dt);
            dataGridView1.DataSource = dt;  

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=Hirushan;Initial Catalog=logindb;Integrated Security=True;Pooling=False;Encrypt=True;TrustServerCertificate=true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Update studenttab set Studentname = @Studentname,DOB = @DOB,Gender = @Gender,Phone= @Phone,Email =@Email where Studentid = @Studentid", con);
            sqlCommand.Parameters.AddWithValue("@Studentid", int.Parse(StudenID.Text));
            sqlCommand.Parameters.AddWithValue("@Studentname", (textBox2.Text));
            sqlCommand.Parameters.AddWithValue("@DOB", (dateTimePicker1.Value));
            sqlCommand.Parameters.AddWithValue("@Gender", (textBox4.Text));
            sqlCommand.Parameters.AddWithValue("@Phone", (textBox5.Text));
            sqlCommand.Parameters.AddWithValue("@Email", (textBox6.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Student Details Update Successfully", "Update", MessageBoxButtons.OK, MessageBoxIcon.Error);
           
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=Hirushan;Initial Catalog=logindb;Integrated Security=True;Pooling=False;Encrypt=True;TrustServerCertificate=true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Delete studenttab where Studentid = @studentid", con);
            sqlCommand.Parameters.AddWithValue("@studentid", int.Parse(StudenID.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Student Details Delete Successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
           
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            StudenID.Text = "";
            textBox2.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            StudenID.Focus();
        }

        private void btndisplay_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=Hirushan;Initial Catalog=logindb;Integrated Security=True;Pooling=False;Encrypt=True;TrustServerCertificate=true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Select * from studenttab ", con);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dt = new DataTable();
            dataAdapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void StudenID_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
