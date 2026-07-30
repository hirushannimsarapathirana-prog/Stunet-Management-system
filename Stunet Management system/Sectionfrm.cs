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
    public partial class Sectionfrm : Form
    {
        public Sectionfrm()
        {
            InitializeComponent();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("INSERT into sectab values (@Sectionid,@Sectionname)", con);
            sqlCommand.Parameters.AddWithValue("@Sectionid", int.Parse(SubjectID.Text));
            sqlCommand.Parameters.AddWithValue("@Sectionname", (subjectname.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Section Details Added Successfully", "save", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SubjectID.Text = "";
            subjectname.Clear();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Select * from sectab", con);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dt = new DataTable();
            dataAdapter.Fill(dt);
            dataGridView1.DataSource = dt;

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Update sectab set Sectionname =@Sectionname where Subjectid=@subjectid", con);
            sqlCommand.Parameters.AddWithValue("@Sectionid", int.Parse(SubjectID.Text));
            sqlCommand.Parameters.AddWithValue("@Sectionname", (subjectname.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Section Details Update  Successfully", "save", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Delete sectab where Sectionid =@Sectionid", con);
            sqlCommand.Parameters.AddWithValue("@Sectionid", int.Parse(SubjectID.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Section Details Delete  Successfully", "save", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnnew_Click(object sender, EventArgs e)
        {

            SubjectID.Text = "";
            subjectname.Clear();
        }

        private void btndisplay_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Select * from sectab", con);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dt = new DataTable();
            dataAdapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
