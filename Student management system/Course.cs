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
using System.Windows.Input;
using System.Windows.Markup;

namespace Student_management_system
{
    public partial class Course : Form
    {
        string Sql = "Data Source=DESKTOP-52RJHIT;Initial Catalog=DBO_Student_Management;Integrated Security=True;";
        public Course()
        {
            InitializeComponent();

        }

        private void Course_Load(object sender, EventArgs e)
        {
            

        }

      
  

        private void Add_btn_Click(object sender, EventArgs e)
        {
            try
            {
                
                SqlConnection conn = new SqlConnection(Sql);
                conn.Open();
                string str = "insert into Course_Table(Course_Name,Course_Credit_Hours)\r\nvalues('" + courseName_txtbox.Text + "'," + CreditHours_TxtBox.Text + ")";
                SqlCommand cmd = new SqlCommand(str, conn);

                int x = cmd.ExecuteNonQuery();

                MessageBox.Show("Course Added: "+x.ToString());
                conn.Close();

            }
            catch (Exception Exc)
            {
                MessageBox.Show(Exc.Message);
                 
            }
           
            
        }

        private void View_Course_btn_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(Sql);
            conn.Open();

            string str = "select * from Course_Table;";

            SqlCommand cmd = new SqlCommand(str, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            BindingSource source = new BindingSource();
            source.DataSource = reader;
            DataTable dt = new DataTable();

            dt.Load(reader);

            dataGridView1.DataSource = source;

            conn.Close();
        }

    }
}
