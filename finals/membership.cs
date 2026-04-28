using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace finals
{
    public partial class membership : Form
    {
        public membership()
        {
            InitializeComponent();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Dashboard nm = new Dashboard();
            nm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Dashboard nm = new Dashboard();
            nm.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void membership_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
            
        }
    }
}
    
