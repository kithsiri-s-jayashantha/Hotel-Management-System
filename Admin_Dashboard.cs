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

namespace Hotel_Management_System
{
    public partial class Admin_Dashboard : Form
    {
        public Admin_Dashboard()
        {
            InitializeComponent();
        }

        private void Admin_Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }
        private void LoadDashboardData()
        {
            string connectionString = Properties.Settings.Default.conString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    // Available Rooms
                    SqlCommand availableCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Rooms WHERE Status = 'Available'", con);

                    //lblAvailableRooms
                    int availableRooms = Convert.ToInt32(availableCmd.ExecuteScalar());

                    // Occupied Rooms
                    SqlCommand occupiedCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Rooms WHERE Status = 'Occupied'", con);

                    int occupiedRooms = Convert.ToInt32(occupiedCmd.ExecuteScalar());

                    // Today's Revenue
                    SqlCommand revenueCmd = new SqlCommand(
                        "SELECT ISNULL(SUM(Amount), 0) " +
                        "FROM Revenue " +
                        "WHERE CAST(RevenueDate AS DATE) = CAST(GETDATE() AS DATE)", con);

                    decimal todayRevenue = Convert.ToDecimal(revenueCmd.ExecuteScalar());

                    // Display values
                    lblAvailableRooms.Text = availableRooms.ToString();
                    lblOccupiedRooms.Text = occupiedRooms.ToString();
                    lblRevenue.Text = "Rs. " + todayRevenue.ToString("N2");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading dashboard: " + ex.Message);
                }
            }
        }
        

        private void btnAdminManage_Click(object sender, EventArgs e)
        {
            AdminManagement adminManage = new AdminManagement();
            adminManage.Show();
            this.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Main main = new Main();
            main.Show();
            this.Close();

        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            customer.Show();
            this.Close();
        }

        private void btnRoomManage_Click(object sender, EventArgs e)
        {
            RoomManagement roomManage = new RoomManagement();
            roomManage.Show();
            this.Close();
        }

        private void lblOccupiedRooms_Click(object sender, EventArgs e)
        {

        }

        private void lblRevenue_Click(object sender, EventArgs e)
        {

        }

        private void btnBooking_Click(object sender, EventArgs e)
        {
            Booking booking = new Booking();
            booking.Show();
            this.Close();
        }

        private void btnComplain_Click(object sender, EventArgs e)
        {

        }

        private void lblAvailableRooms_Click(object sender, EventArgs e)
        {

        }
    }
}
