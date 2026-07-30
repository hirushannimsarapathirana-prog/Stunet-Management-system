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
    public partial class attendencefrm : Form
    {
        public attendencefrm()
        {
            InitializeComponent();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Insert into attendencetab values(@AttendenceId,@Studentname,@Course,@Status,@Month,@No_of_Days)", con);
            sqlCommand.Parameters.AddWithValue("@AttendenceId", int.Parse(TeacherID.Text));
            sqlCommand.Parameters.AddWithValue("@Studentname",(textBox2.Text));
            sqlCommand.Parameters.AddWithValue("@Course", (textBox1.Text));
            sqlCommand.Parameters.AddWithValue("@Status", (textBox4.Text));
            sqlCommand.Parameters.AddWithValue("@Month", (textBox5.Text));
            sqlCommand.Parameters.AddWithValue("@No_of_Days",(textBox6.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Attendence Details Added Successfully", "save", MessageBoxButtons.OK, MessageBoxIcon.Error);



        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Select * from attendencetab",con);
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
            SqlCommand sqlCommand = new SqlCommand("Update attendencetab Set Studentname = @Studentname,Course = @Course,Status = @Status,Month = @Month,No_of_Days = @No_of_Days where AttendenceId = @AttendenceId", con);
            sqlCommand.Parameters.AddWithValue("@AttendenceId", int.Parse(TeacherID.Text));
            sqlCommand.Parameters.AddWithValue("@Studentname", (textBox2.Text));
            sqlCommand.Parameters.AddWithValue("@Course", (textBox1.Text));
            sqlCommand.Parameters.AddWithValue("@Status", (textBox4.Text));
            sqlCommand.Parameters.AddWithValue("@Month", (textBox5.Text));
            sqlCommand.Parameters.AddWithValue("@No_of_Days",(textBox6.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Attendence Details Update Successfully", "save", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Delete attendencetab  where AttendenceId = @AttendenceId", con);
            sqlCommand.Parameters.AddWithValue("@AttendenceId", int.Parse(TeacherID.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Attendence Details Delete Successfully", "save", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            SqlCommand sqlCommand = new SqlCommand("Select * from attendencetab", con);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dt = new DataTable(); 
            dataAdapter.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();

        }
    }
}
