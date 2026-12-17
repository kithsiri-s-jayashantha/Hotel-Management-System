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
    public partial class RoomManagement : Form
    {
        public RoomManagement()
        {
            InitializeComponent();
        }

        private void RoomManagement_Load(object sender, EventArgs e)
        {
            RoomTypeCombo.Items.Add("Single");
            RoomTypeCombo.Items.Add("Double");
            RoomTypeCombo.Items.Add("Suite");
            RoomTypeCombo.SelectedIndex = 0;

            ComboStatus.Items.Add("Available");
            ComboStatus.Items.Add("Occupied");
            ComboStatus.SelectedIndex = 0;
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string connectionString = Properties.Settings.Default.conString;
            SqlConnection con = new SqlConnection(connectionString);

            try
            {
                string RoomID = txtFilterRoomID.Text;

                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Rooms WHERE RoomID = @RoomID", con);
                cmd.Parameters.AddWithValue("@RoomID", RoomID);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                RoomDataGrid.DataSource = dt;

                // Bind the data to a DataGridView or any other control
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }

            finally
            { con.Close(); }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            string connectionString = Properties.Settings.Default.conString;
            SqlConnection con = new SqlConnection(connectionString);

            try
            {

                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Rooms", con);
                

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                RoomDataGrid.DataSource = dt;

                // Bind the data to a DataGridView or any other control
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }

            finally
            { con.Close(); }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string connectionString = Properties.Settings.Default.conString;
            SqlConnection con = new SqlConnection(connectionString);

            try
            {
                string RoomID = txtRoomID.Text;
                string RoomType = RoomTypeCombo.SelectedItem.ToString();
                double Price = double.Parse(txtPrice.Text);
                string Status = ComboStatus.SelectedItem.ToString();
                
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Rooms (RoomID, RoomType, Price, Status) VALUES (@RoomID, @RoomType, @Price, @Status)", con);
                cmd.Parameters.AddWithValue("@RoomID", RoomID);
                cmd.Parameters.AddWithValue("@RoomType", RoomType);
                cmd.Parameters.AddWithValue("@Price", Price);
                cmd.Parameters.AddWithValue("@Status", Status); 
                cmd.ExecuteNonQuery();

                MessageBox.Show("Room added successfully!");
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }

            finally
            { con.Close(); }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            customer.Show();
            this.Close();
        }
    }
}
