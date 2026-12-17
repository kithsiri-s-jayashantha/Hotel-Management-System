using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void Admin_Button_Click(object sender, EventArgs e)
        {
            Main main = new Main();
            Admin admin = new Admin();

            main.Visible = false;
            
            admin.Show();
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
           
        }
    }
}
