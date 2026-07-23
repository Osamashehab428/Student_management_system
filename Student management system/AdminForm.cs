using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_management_system
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void Back_Btn_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (AdminorStudnet_txtbox.Text == "Admin" && Password_Txtbox.Text == "AdminPassword" && Admin_radio_btun.Checked)
            {
                new InternalAdminForm().Show();
                this.Hide();
            }
            else if (Admin_radio_btun.Text == "Student" && Password_Txtbox.Text == "StudentPassword" && Student_radio_btn.Checked) 
            {
                new StudentForm().Show();
                this.Hide();
            }
            else if((AdminorStudnet_txtbox.Text != "Admin" ||  Password_Txtbox.Text != "AdminPassword" )&& Admin_radio_btun.Checked == false )
            {
                MessageBox.Show("Please enter the right name and password and click the right radio button");
            }
            else if ((AdminorStudnet_txtbox.Text != "Student" || Password_Txtbox.Text != "AdminPassword") && Student_radio_btn.Checked == false)
            {
                MessageBox.Show("Please enter the right name and password then click the right radio button.");
            }
            
        }
    }
}
