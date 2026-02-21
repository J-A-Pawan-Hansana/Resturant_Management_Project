using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class OrderListForm : Form
    {
        public OrderListForm()
        {
            InitializeComponent();
            this.Text = "Delivery Orders"; // set form title
            LoadOrders(); // always load delivery only
        }

        private void LoadOrders()
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT OrderID, OrderDate, TotalAmount, IsPaid FROM Orders WHERE OrderType = 'Delivery'", con);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOrders.DataSource = dt;

                if (dgvOrders.Columns.Contains("IsPaid"))
                    dgvOrders.Columns["IsPaid"].ReadOnly = false;

                if (dgvOrders.Columns.Contains("OrderID"))
                    dgvOrders.Columns["OrderID"].ReadOnly = true;

                if (dgvOrders.Columns.Contains("OrderDate"))
                    dgvOrders.Columns["OrderDate"].ReadOnly = true;

                if (dgvOrders.Columns.Contains("TotalAmount"))
                    dgvOrders.Columns["TotalAmount"].ReadOnly = true;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                foreach (DataGridViewRow row in dgvOrders.Rows)
                {
                    if (row.Cells["OrderID"].Value == null) continue;

                    int orderId = Convert.ToInt32(row.Cells["OrderID"].Value);
                    bool isPaid = Convert.ToBoolean(row.Cells["IsPaid"].Value);

                    SqlCommand cmd = new SqlCommand("UPDATE Orders SET IsPaid=@paid WHERE OrderID=@id", con);
                    cmd.Parameters.AddWithValue("@paid", isPaid);
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Order statuses updated successfully.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadOrders();
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // optional: handle cell clicks if needed
        }

        private void cmbOrderType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
