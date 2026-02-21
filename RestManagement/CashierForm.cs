using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class CashierForm : Form
    {
        private decimal totalAmount = 0;
        private string currentOrderType = "";

        public CashierForm()
        {
            InitializeComponent();
            InitializeDialPad();
            InitializeDataGridView();
        }

        private void InitializeDataGridView()
        {
            dgvOrderDetails.Columns.Clear();
            dgvOrderDetails.Columns.Add("DishName", "Dish Name");
            dgvOrderDetails.Columns.Add("Price", "Price");
            dgvOrderDetails.Columns["Price"].DefaultCellStyle.Format = "0.00";
        }

        private void InitializeDialPad()
        {
            int x = 0, y = 0;
            for (int i = 1; i <= 9; i++)
            {
                Button btn = new Button
                {
                    Text = i.ToString(),
                    Tag = i.ToString(),
                    Size = new Size(50, 50),
                    Location = new Point(x, y)
                };
                btn.Click += DialPadButton_Click;
                panelDialPad.Controls.Add(btn);

                x += 55;
                if (i % 3 == 0)
                {
                    x = 0;
                    y += 55;
                }
            }

            // Button 0
            Button btn0 = new Button
            {
                Text = "0",
                Tag = "0",
                Size = new Size(50, 50),
                Location = new Point(55, 165)
            };
            btn0.Click += DialPadButton_Click;
            panelDialPad.Controls.Add(btn0);

            // Clear button
            Button btnC = new Button
            {
                Text = "C",
                Tag = "C",
                Size = new Size(50, 50),
                Location = new Point(0, 165)
            };
            btnC.Click += DialPadButton_Click;
            panelDialPad.Controls.Add(btnC);
        }

        private void DialPadButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            if (btn.Tag.ToString() == "C")
                txtPaidAmount.Text = "0";
            else
            {
                if (txtPaidAmount.Text == "0") txtPaidAmount.Text = "";
                txtPaidAmount.Text += btn.Tag.ToString();
            }

            UpdateBalance();
        }

        private void UpdateBalance()
        {
            if (decimal.TryParse(txtPaidAmount.Text, out decimal paid))
                txtBalance.Text = (paid - totalAmount).ToString("0.00");
        }

        private void btnLoadOrder_Click(object sender, EventArgs e)
        {
            dgvOrderDetails.Rows.Clear();

            if (!int.TryParse(txtOrderID.Text, out int orderId))
            {
                MessageBox.Show("Enter a valid Order ID.");
                return;
            }

            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();

                // Check order type and payment status
                SqlCommand cmdCheck = new SqlCommand(
                    "SELECT OrderType, IsPaid FROM Orders WHERE OrderID=@id", con);
                cmdCheck.Parameters.AddWithValue("@id", orderId);

                var readerCheck = cmdCheck.ExecuteReader();
                if (!readerCheck.Read())
                {
                    readerCheck.Close();
                    MessageBox.Show("Order not found.");
                    return;
                }

                string orderType = readerCheck["OrderType"].ToString();
                bool isPaid = Convert.ToBoolean(readerCheck["IsPaid"]);
                readerCheck.Close();

                // ✅ Allow Dining & TakeAway only
                if (orderType != "Dining" && orderType != "Takeaway")
                {
                    MessageBox.Show("Only Dining or TakeAway orders can be processed.");
                    return;
                }

                if (isPaid)
                {
                    MessageBox.Show("This order has already been paid.");
                    return;
                }

                // Save order type for receipt
                currentOrderType = orderType;

                // Load order details
                SqlCommand cmd = new SqlCommand(
                    "SELECT DishName, Price FROM OrderDetails WHERE OrderID=@id", con);
                cmd.Parameters.AddWithValue("@id", orderId);

                var reader = cmd.ExecuteReader();
                totalAmount = 0;

                while (reader.Read())
                {
                    dgvOrderDetails.Rows.Add(reader["DishName"], reader["Price"]);
                    totalAmount += Convert.ToDecimal(reader["Price"]);
                }
                reader.Close();
            }

            lblTotal.Text = $"Total: Rs.{totalAmount:0.00}";
            txtPaidAmount.Text = "0";
            txtBalance.Text = totalAmount.ToString("0.00");
        }

        private void btnSaveReceipt_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtPaidAmount.Text, out decimal paid))
            {
                MessageBox.Show("Enter valid amount paid.");
                return;
            }

            string orderIdText = txtOrderID.Text;

            if (string.IsNullOrEmpty(orderIdText))
            {
                MessageBox.Show("Enter Order ID.");
                return;
            }

            // ✅ Show order type in receipt
            string receiptText = $"=== Restaurant Receipt ===\n" +
                                 $"Order ID: {orderIdText}\n" +
                                 $"Order Type: {currentOrderType}\n" +
                                 $"Date: {DateTime.Now}\n\n";

            foreach (DataGridViewRow row in dgvOrderDetails.Rows)
            {
                if (row.Cells[0].Value != null)
                    receiptText += $"{row.Cells[0].Value} - Rs.{row.Cells[1].Value}\n";
            }

            receiptText += $"\nTotal: Rs.{totalAmount:0.00}\nPaid: Rs.{paid:0.00}\nBalance: Rs.{paid - totalAmount:0.00}\n";
            receiptText += "=========================\n";

            // Save payment and mark order as paid
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    // Insert payment
                    SqlCommand cmdPayment = new SqlCommand(
                        "INSERT INTO Payments (OrderID, PaidAmount, Balance, PaymentDate) VALUES (@oid, @paid, @bal, @date)",
                        con, transaction);
                    cmdPayment.Parameters.AddWithValue("@oid", orderIdText);
                    cmdPayment.Parameters.AddWithValue("@paid", paid);
                    cmdPayment.Parameters.AddWithValue("@bal", paid - totalAmount);
                    cmdPayment.Parameters.AddWithValue("@date", DateTime.Now);
                    cmdPayment.ExecuteNonQuery();

                    // Update order status
                    SqlCommand cmdUpdateOrder = new SqlCommand(
                        "UPDATE Orders SET IsPaid=1 WHERE OrderID=@oid", con, transaction);
                    cmdUpdateOrder.Parameters.AddWithValue("@oid", orderIdText);
                    cmdUpdateOrder.ExecuteNonQuery();

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error saving payment: " + ex.Message);
                    return;
                }
            }

            // Save receipt file
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text File|*.txt";
                sfd.FileName = $"Receipt_Order{orderIdText}_{DateTime.Now:yyyyMMdd_HHmm}.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                    File.WriteAllText(sfd.FileName, receiptText);
            }

            MessageBox.Show("Receipt and Order saved successfully!");

            // Reset UI
            txtPaidAmount.Text = "0";
            txtBalance.Text = "0";
            dgvOrderDetails.Rows.Clear();
            lblTotal.Text = "Total: Rs.0.00";
            txtOrderID.Text = "";
            totalAmount = 0;
            currentOrderType = "";
        }

        private void CashierForm_Load(object sender, EventArgs e)
        {
            // Optional: code to run on form load
        }

        private void txtPaidAmount_TextChanged(object sender, EventArgs e)
        {
            UpdateBalance();
        }

        private void dgvOrderDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional: handle clicks on grid if needed
        }
    }
}
