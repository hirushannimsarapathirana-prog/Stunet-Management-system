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

namespace Stunet_Management_system
{
    public partial class Teacherfrm : Form
    {
        public Teacherfrm()
        {
            InitializeComponent();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Insert into teachertab values ( @Teacherid,@Teachername,@Subject,@Gender,@Phone,@Email)",con);
            sqlCommand.Parameters.AddWithValue("@Teacherid", int.Parse(TeacherID.Text));
            sqlCommand.Parameters.AddWithValue("@Teachername", (textBox2.Text));
            sqlCommand.Parameters.AddWithValue("@Subject", (textBox1.Text));
            sqlCommand.Parameters.AddWithValue("@Gender", (textBox4.Text));
            sqlCommand.Parameters.AddWithValue("@Phone", (textBox5.Text)); 
            sqlCommand.Parameters.AddWithValue("@Email", (textBox6.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Teacher Details Added Successfully", "save", MessageBoxButtons.OK, MessageBoxIcon.Error);
            TeacherID.Text = "";
            textBox1.Clear();
            textBox2.Clear();
            textBox4.Clear();   
            textBox5.Clear();
            textBox6.Clear();

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("select * from teachertab ", con);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dt = new DataTable();
            dataAdapter.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Update  teachertab set Teachername = @Teachername,Subject = @Subject,Gender = @Gender,Phone = @Phone,Email = @Email where Teacherid = @Teacherid ", con);
            sqlCommand.Parameters.AddWithValue("@Teacherid", int.Parse(TeacherID.Text));
            sqlCommand.Parameters.AddWithValue("@Teachername", (textBox2.Text));
            sqlCommand.Parameters.AddWithValue("@Subject", (textBox1.Text));
            sqlCommand.Parameters.AddWithValue("@Gender", (textBox4.Text));
            sqlCommand.Parameters.AddWithValue("@Phone", (textBox5.Text));
            sqlCommand.Parameters.AddWithValue("@Email", (textBox6.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Teacher Details Update Successfully", "save", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand(" Delete teachertab where Teacherid =@Teacherid ", con);
            sqlCommand.Parameters.AddWithValue("@Teacherid", int.Parse(TeacherID.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Teacher Details Delete Successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnnew_Click(object sender, EventArgs e)
        {
            TeacherID.Text = "";
            textBox1.Clear();
            textBox2.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
        }

        private void btndisplay_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlcommand = new SqlCommand("Select * from teachertab",con);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlcommand);    
            DataTable dt = new DataTable();
            dataAdapter.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();


        }
    }
}
