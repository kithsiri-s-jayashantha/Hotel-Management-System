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

namespace Hotel_Management_System
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void Exit_Button_Click(object sender, EventArgs e)
        {
            Main main = new Main();
            main.Show();
            this.Close();
        }

        private void Enter_Button_Click(object sender, EventArgs e)
        {
            

            string connectionString = Properties.Settings.Default.conString;
            SqlConnection con = new SqlConnection(connectionString);

            try
            {

                string AdminCode = "Admin123";
                string EnteredCode = AdminCode_Text.Text;
                string AdminID = AdminID_Text.Text;
                string Username = Username_Text.Text;

                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM Admins WHERE AdminID = @AdminID AND Username = @Username", con);

                cmd.Parameters.AddWithValue("@AdminID", AdminID);
                cmd.Parameters.AddWithValue("@Username", Username);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                if (AdminCode == EnteredCode)
                {

                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show($"Welcome, {Username} (ID: {AdminID})!", "Access Granted");
                        Admin_Dashboard dashboard = new Admin_Dashboard();
                        dashboard.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Admin ID or Username.", "Error");
                    }
                }
                else
                {
                    MessageBox.Show("Incorrect Admin Code. Please try again.", "Error");
                }
                

            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid input. Please try again.", "Error");
            }
            finally
            {
                con.Close();
            }

            

            
        }

        private void AdminID_Text_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
