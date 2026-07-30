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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Stunet_Management_system
{
    public partial class subjectfrm : Form
    {
        public subjectfrm()
        {
            InitializeComponent();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("INSERT into subjecttab values (@Subjectid,@Subjectname)", con);
            sqlCommand.Parameters.AddWithValue("@Subjectid", int.Parse(SubjectID.Text));
            sqlCommand.Parameters.AddWithValue("@Subjectname", (subjectname.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Subject Details Added Successfully", "save", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SubjectID.Text = "";
            subjectname.Clear();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Select * from subjecttab", con);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dt = new DataTable();
            dataAdapter.Fill(dt);
            dataGridView1.DataSource = dt;

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Update subjecttab set Subjectname =@Subjectname where Subjectid=@subjectid", con);
            sqlCommand.Parameters.AddWithValue("@Subjectid", int.Parse(SubjectID.Text));
            sqlCommand.Parameters.AddWithValue("@Subjectname", (subjectname.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Subject Details Update  Successfully", "save", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source = Hirushan; Initial Catalog = logindb; Integrated Security = True; Pooling = False; Encrypt = True; TrustServerCertificate = true");
            con.Open();
            SqlCommand sqlCommand = new SqlCommand("Delete subjecttab where Subjectid =@subjectid", con);
            sqlCommand.Parameters.AddWithValue("@Subjectid", int.Parse(SubjectID.Text));
            sqlCommand.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Subject Details Delete  Successfully", "save", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            SqlCommand sqlCommand = new SqlCommand("Select * from subjecttab", con);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dt = new DataTable();
            dataAdapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
