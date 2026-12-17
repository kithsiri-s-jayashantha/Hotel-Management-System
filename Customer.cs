using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Hotel_Management_System
{
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Customer_Load(object sender, EventArgs e)
        {
            CustomerTypeCombo.Items.Add("Check-in Customer");
            CustomerTypeCombo.Items.Add("Booking Customer");
            CustomerTypeCombo.SelectedIndex = 0;

            RoomTypeCombo.Items.Add("Single");
            RoomTypeCombo.Items.Add("Double");
            RoomTypeCombo.Items.Add("Suite");
            RoomTypeCombo.SelectedIndex = 0;
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            string connectionString = Properties.Settings.Default.conString;
            SqlConnection con = new SqlConnection(connectionString);

            try
            {
                

                string customerpattern = @"^C[0-9]{3}$";
                string CustomerID;
                if (!Regex.IsMatch(txtCustomerID.Text, customerpattern))
                {
                    errorProvider1.SetError(txtCustomerID, "Customer ID must be Like C001");
                    return;
                }
                else {
                    CustomerID = txtCustomerID.Text;
                }

                string IDnumberpattern = @"^[0-9]{12}$";
                string IDnumber;
                if (!Regex.IsMatch(txtIDnumber.Text, IDnumberpattern))
                {
                    errorProvider1.SetError(txtIDnumber, "ID Number must contain 12 number");
                    return;
                }
                else {
                    IDnumber = txtIDnumber.Text;
                }

                string Namepattern = @"^[A-Za-z]+([A-Za-z]+)*$";
                string Name;
                if (!Regex.IsMatch(txtCustomerName.Text, Namepattern))
                {
                    errorProvider1.SetError(txtCustomerName, "Each word must start with a capital letter");
                    return;
                }
                else {
                    Name = txtCustomerName.Text;
                }

                int Phone = Convert.ToInt32(txtPhone.Text);

                string CustomerType = CustomerTypeCombo.SelectedItem.ToString();
          
                string Roompattern = @"^R[0-9]{3}$";
                string RoomID;
                if (!Regex.IsMatch(txtRoomID.Text, Roompattern))
                {
                    errorProvider1.SetError(txtRoomID, "Room ID must be Like R001");
                    return;
                }
                else {
                    RoomID = txtRoomID.Text;
                }

                string RoomType = RoomTypeCombo.SelectedItem.ToString();

                con.Open();

                // 1. Check whether the room exists and is available
                SqlCommand checkRoom = new SqlCommand(
                    "SELECT Status FROM Rooms WHERE RoomID = @RoomID", con);

                checkRoom.Parameters.AddWithValue("@RoomID", RoomID);

                object result = checkRoom.ExecuteScalar();

                if (result == null)
                {
                    MessageBox.Show("Room ID not found!");
                    return;
                }

                string roomStatus = result.ToString();

                if (roomStatus == "Occupied")
                {
                    MessageBox.Show("This room is already occupied!");
                    return;
                }

                // 2. Insert customer details
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Customers " +
                    "(CustomerID, Name, IDnumber, Phone, CustomerType, RoomID) " +
                    "VALUES " +
                    "(@CustomerID, @Name, @IDnumber, @Phone, @CustomerType, @RoomID)", con);

                cmd.Parameters.AddWithValue("@CustomerID", CustomerID);
                cmd.Parameters.AddWithValue("@Name", Name);
                cmd.Parameters.AddWithValue("@IDnumber", IDnumber);
                cmd.Parameters.AddWithValue("@Phone", Phone);
                cmd.Parameters.AddWithValue("@CustomerType", CustomerType);
                cmd.Parameters.AddWithValue("@RoomID", RoomID);

                cmd.ExecuteNonQuery();

                // 3. Update room status
                SqlCommand cmd2 = new SqlCommand(
                    "UPDATE Rooms SET Status = 'Occupied' WHERE RoomID = @RoomID", con);

                cmd2.Parameters.AddWithValue("@RoomID", RoomID);

                cmd2.ExecuteNonQuery();

                MessageBox.Show("Customer Check-In successfully!");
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

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            string connectionString = Properties.Settings.Default.conString;
            SqlConnection con = new SqlConnection(connectionString);

            try
            {
                string CustomerID = checkOutCustomerID.Text;
                string RoomID = checkOutRoomID.Text;

                con.Open();

                // 1. Get room price
                SqlCommand getPrice = new SqlCommand(
                    "SELECT Price FROM Rooms WHERE RoomID = @RoomID", con);

                getPrice.Parameters.AddWithValue("@RoomID", RoomID);

                object result = getPrice.ExecuteScalar();

                if (result == null)
                {
                    MessageBox.Show("Room ID not found!");
                    return;
                }

                decimal price = Convert.ToDecimal(result);

                // 2. Add room price to Revenue table
                SqlCommand revenueCmd = new SqlCommand(
                    "INSERT INTO Revenue (RoomID, Amount) " +
                    "VALUES (@RoomID, @Amount)", con);

                revenueCmd.Parameters.AddWithValue("@RoomID", RoomID);
                revenueCmd.Parameters.AddWithValue("@Amount", price);

                revenueCmd.ExecuteNonQuery();

                // 3. Make the room Available
                SqlCommand roomCmd = new SqlCommand(
                    "UPDATE Rooms SET Status = 'Available' " +
                    "WHERE RoomID = @RoomID", con);

                roomCmd.Parameters.AddWithValue("@RoomID", RoomID);

                roomCmd.ExecuteNonQuery();

                // 4. Delete customer after checkout
                SqlCommand customerCmd = new SqlCommand(
                    "DELETE FROM Customers " +
                    "WHERE CustomerID = @CustomerID", con);

                customerCmd.Parameters.AddWithValue("@CustomerID", CustomerID);

                customerCmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Customer Check-Out successfully!\n" +
                    "Revenue Added: Rs. " + price.ToString("N2"));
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

        private void btnView_Click(object sender, EventArgs e)
        {
            CustomerDataView customerDataView = new CustomerDataView();
            customerDataView.Show();
            this.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Admin_Dashboard dashboard = new Admin_Dashboard();
            dashboard.Show();
            this.Close();
        }
    }
}
