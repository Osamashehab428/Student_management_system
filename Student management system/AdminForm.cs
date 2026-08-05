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
            try
            {


                if (AdminorStudnet_txtbox.Text == "Student" && Password_Txtbox.Text == "StudentPassword" && Student_radio_btn.Checked)
                {
                    new StudentForm().Show();
                    this.Hide();
                }
                if (AdminorStudnet_txtbox.Text == "Admin" && Password_Txtbox.Text == "AdminPassword" && Admin_radio_btun.Checked )
                {
                    new InternalAdminForm().Show();
                    this.Hide();
                }

                else
                {
                    MessageBox.Show("please enter the right name and password and click on the right radio button ....");
                }
              
                 
            }
            catch (Exception EXC)
            {

                MessageBox.Show(EXC.Message);
            }
            
           
            
            
        }
    }
}
