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
using System.Data.SqlClient;

namespace Hotel_Management_System
{
    public partial class CustomerDataView : Form
    {
        public CustomerDataView()
        {
            InitializeComponent();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string connectionString = Properties.Settings.Default.conString;
            SqlConnection con = new SqlConnection(connectionString);

            try
            {
                string CustomerID = txtCustomerID.Text;
                string RoomID = txtRoomID.Text;

                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Customers WHERE CustomerID = @CustomerID", con);
                SqlCommand cmd1 = new SqlCommand("SELECT * FROM Rooms WHERE RoomID = @RoomID", con);

                cmd.Parameters.AddWithValue("@CustomerID", CustomerID);
                cmd1.Parameters.AddWithValue("@RoomID", RoomID);
                cmd.ExecuteNonQuery();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
               
                CustomerDataGrid.DataSource = dt;
                

            }
            
            catch(Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }

            finally
            {
                con.Close();
            }
        }

        private void btnViewData_Click(object sender, EventArgs e)
        {
            string connectionString = Properties.Settings.Default.conString;
            SqlConnection con = new SqlConnection(connectionString);

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM Customers", con);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Customer table is empty!",
                                    "No Data",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    CustomerDataGrid.DataSource = null;
                }
                else
                {
                    CustomerDataGrid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            customer.Show();
            this.Close();
        }

        private void CustomerDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
