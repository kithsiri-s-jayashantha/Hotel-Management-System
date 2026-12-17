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
using System.Text.RegularExpressions;

namespace Hotel_Management_System
{ 
    public partial class AdminManagement : Form
    {
        public AdminManagement()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            string connectionString = Properties.Settings.Default.conString;
            SqlConnection con = new SqlConnection(connectionString);

            try
            {

                string AdminID;

                string admin = @"^AD[0-9]{3}$";
                if (!Regex.IsMatch(txtAdminID.Text, admin))
                {
                    errorProvider1.SetError(txtAdminID, "Admin must be like AD001");
                    return;
                }
                else {
                    AdminID = txtAdminID.Text;
                }
                
                string Name;

                string name = @"^[A-Za-z]+([A-Za-z]+)*$";
                if (!Regex.IsMatch(txtName.Text, name))
                {
                    errorProvider1.SetError(txtName, "Invalid Name");
                    return;
                }
                else {
                    Name = txtName.Text;
                }

                string Username;

                string username = @"^[A-Za-z]+[0-9]{4}";
                if (!Regex.IsMatch(txtUsername.Text, username))
                {
                    errorProvider1.SetError(txtUsername, "UserName must be like Pasindu0000");
                    return;
                }
                else {
                    Username = txtUsername.Text;
                }

                string Email;

                string email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!Regex.IsMatch(txtEmail.Text, email))
                {
                    errorProvider1.SetError(txtEmail, "Invalid Email");
                    return;
                }
                else {
                    Email = txtEmail.Text;
                }

                int Phone = Convert.ToInt32(txtPhone.Text);

                con.Open();

                SqlCommand cmd = new SqlCommand("INSERT INTO Admins (AdminID, Name, Username, Email, Phone) VALUES (@AdminID, @Name, @Username, @Email, @Phone)", con);

                cmd.Parameters.AddWithValue("@AdminID", AdminID);
                cmd.Parameters.AddWithValue("@Name", Name);
                cmd.Parameters.AddWithValue("@Username", Username);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@Phone", Phone);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Admin added successfully!");

            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnClear1_Click(object sender, EventArgs e)
        {
            txtAdminID.Clear();
            txtName.Clear();
            txtUsername.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
        }

        private void btnClear2_Click(object sender, EventArgs e)
        {
            txtSearchID.Clear();
            txtSearchUsername.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string connectionString = Properties.Settings.Default.conString;
            SqlConnection con = new SqlConnection(connectionString);

            try
            {

                string AdminID = txtSearchID.Text;
                string Username = txtSearchUsername.Text;

                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM Admins WHERE AdminID = @AdminID OR Username = @Username", con);

                cmd.Parameters.AddWithValue("@AdminID", AdminID);
                cmd.Parameters.AddWithValue("@Username", Username);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Admin Found!");
                    AdminDataGrid.DataSource = dt;
                   
                }
                else
                {
                    MessageBox.Show("Admin not found.");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot Find Admin: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Admin_Dashboard dashboard = new Admin_Dashboard();
            dashboard.Show();
            this.Close();
        }
    }
}
