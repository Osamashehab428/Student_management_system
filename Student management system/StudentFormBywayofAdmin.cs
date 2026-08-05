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

namespace Student_management_system
{
    public partial class StudentFormBywayofAdmin : Form
    {
        string sql = "Data Source=DESKTOP-52RJHIT;Initial Catalog=DBO_Student_Management_System;Integrated Security=True;";
        public StudentFormBywayofAdmin()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void Add_btn_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(sql);
            conn.Open();

            string sqlCommand = "insert into Student_Table(Student_Name, Sudent_Age, Student_Grade)" 
                           + "values('"+StudentName_txtbox.Text+"',"+StudentAge_Txtbox.Text+","+Grade_Txtbox.Text+")";
            SqlCommand cmd = new SqlCommand(sqlCommand, conn);

            int x =cmd.ExecuteNonQuery();

            MessageBox.Show(x.ToString());
            conn.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(sql);
            conn.Open();

            string str = "select * from Student_Table;";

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
