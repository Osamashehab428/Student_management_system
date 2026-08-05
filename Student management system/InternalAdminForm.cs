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
    public partial class InternalAdminForm : Form
    {
        public InternalAdminForm()
        {
            InitializeComponent();
        }

        private void coursesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new StudentFormBywayofAdmin().Show();
            this.Hide();
        }

        private void opToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Course().Show();
            this.Hide();
        }

        private void openToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new GradesByWayOfAdmin().Show();
            this.Hide();

        }
    }
}
