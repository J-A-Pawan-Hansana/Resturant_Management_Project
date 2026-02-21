using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class MenuForm : Form
    {
       

        private decimal totalAmount = 0;

        public MenuForm()
        {
            InitializeComponent();

            // Event bindings
            btnBack.Click += BtnBack_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;
            cmbOrderType.SelectedIndexChanged += CmbOrderType_SelectedIndexChanged;

            // Load UI data
            LoadCategories();

            cmbOrderType.Items.AddRange(new string[] { "Dining", "Takeaway", "Delivery" });
            cmbOrderType.SelectedIndex = 0;

            for (int i = 1; i <= 20; i++)
                cmbTable.Items.Add(i);
            cmbTable.SelectedIndex = 0;
        }

        // ===== Category & Item Loading =====
        private void LoadCategories()
        {
            flowCategories.Controls.Clear();
            flowCategories.Visible = true;
            flowItems.Visible = false;

            btnAddCategory.Visible = true;
            btnBack.Visible = false;

            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT CategoryName, Image FROM Categories", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string name = reader["CategoryName"].ToString();
                    byte[] imgBytes = reader["Image"] != DBNull.Value ? (byte[])reader["Image"] : null;

                    Panel card = new Panel
                    {
                        Width = 180,
                        Height = 200,
                        Margin = new Padding(10),
                        BackColor = Color.White,
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    PictureBox pic = new PictureBox
                    {
                        Dock = DockStyle.Top,
                        Height = 150,
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        Cursor = Cursors.Hand
                    };
                    if (imgBytes != null)
                        using (var ms = new MemoryStream(imgBytes))
                            pic.Image = Image.FromStream(ms);
                    else
                        pic.BackColor = Color.LightGray;

                    Label lbl = new Label
                    {
                        Text = name,
                        Dock = DockStyle.Bottom,
                        Height = 40,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold)
                    };

                    card.Controls.Add(pic);
                    card.Controls.Add(lbl);

                    // Click category → show items
                    pic.Click += (sender, args) =>
                    {
                        flowCategories.Visible = false;
                        flowItems.Visible = true;
                        btnBack.Visible = true;
                        btnAddCategory.Visible = false;
                        LoadItems(name);
                    };

                    flowCategories.Controls.Add(card);
                }
            }
        }

        private void LoadItems(string categoryName)
        {
            flowItems.Controls.Clear();
            flowItems.Visible = true;
            flowCategories.Visible = false;

            btnBack.Visible = true;
            btnBack.BringToFront();
            btnAddCategory.Visible = false;

            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT DishID, DishName, Price, IsAvailable, Image FROM Menu WHERE Category=@cat", con);
                cmd.Parameters.AddWithValue("@cat", categoryName);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int dishId = Convert.ToInt32(reader["DishID"]);
                    string name = reader["DishName"].ToString();
                    decimal price = Convert.ToDecimal(reader["Price"]);
                    bool available = Convert.ToBoolean(reader["IsAvailable"]);
                    byte[] imgBytes = reader["Image"] != DBNull.Value ? (byte[])reader["Image"] : null;
                    Image img = null;

                    if (imgBytes != null)
                    {
                        using (var ms = new MemoryStream(imgBytes))
                            img = Image.FromStream(ms);
                    }

                    var dishCard = new DishCardControl();
                    dishCard.SetDish(name, price, dishId, img, available);

                    dishCard.OnAddToOrder += (s, orderItem) =>
                    {
                        bool exists = false;
                        for (int i = 0; i < lstOrder.Items.Count; i++)
                        {
                            OrderItem existing = (OrderItem)lstOrder.Items[i];
                            if (existing.DishID == orderItem.DishID)
                            {
                                existing.Quantity += orderItem.Quantity;
                                existing.Price += orderItem.Price;
                                lstOrder.Items[i] = existing;
                                exists = true;
                                break;
                            }
                        }

                        if (!exists)
                            lstOrder.Items.Add(orderItem);

                        totalAmount += orderItem.Price;
                        lblTotal.Text = $"Total Price: Rs.{totalAmount:0.00}";
                    };

                    flowItems.Controls.Add(dishCard);
                }
            }
        }

        // ===== Order Panel Buttons =====
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (lstOrder.SelectedIndex != -1)
            {
                OrderItem selected = (OrderItem)lstOrder.SelectedItem;
                totalAmount -= selected.Price;
                lblTotal.Text = $"Total Price: Rs.{totalAmount:0.00}";
                lstOrder.Items.RemoveAt(lstOrder.SelectedIndex);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            lstOrder.Items.Clear();
            totalAmount = 0;
            lblTotal.Text = "Total Price: Rs.0.00";
        }

       

        private void BtnBack_Click(object sender, EventArgs e)
        {
            flowItems.Visible = false;
            flowCategories.Visible = true;
            btnBack.Visible = false;
            btnAddCategory.Visible = true;
        }

        private void BtnAddCategory_Click(object sender, EventArgs e)
        {
            using (CategoryForm catForm = new CategoryForm())
            {
                catForm.ShowDialog();
                LoadCategories();
            }
        }

        // ===== Order Type selection =====
        private void CmbOrderType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string orderType = cmbOrderType.SelectedItem?.ToString();
            cmbTable.Visible = orderType == "Dining";
            if (!cmbTable.Visible) cmbTable.SelectedIndex = -1;
        }

        // ===== Save Order =====
        private void btnSaveAndDownload_Click(object sender, EventArgs e)
        {
            if (lstOrder.Items.Count == 0)
            {
                MessageBox.Show("No items in the order.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string orderType = cmbOrderType.SelectedItem?.ToString() ?? "Dining";
            int tableNumber = 0;

            if (orderType == "Dining")
            {
                if (cmbTable.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a table number for Dining orders.",
                                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                tableNumber = Convert.ToInt32(cmbTable.SelectedItem);
            }

            DateTime orderDate = DateTime.Now;
            string tableNoText = orderType == "Dining" ? tableNumber.ToString() : "N/A";

            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    // Save order
                    SqlCommand cmdOrder = new SqlCommand(
                        "INSERT INTO Orders (OrderDate, OrderType, TableNo, TotalAmount, IsPaid) " +
                        "OUTPUT INSERTED.OrderID " +
                        "VALUES (@date, @type, @table, @total, 0)",
                        con, transaction);

                    cmdOrder.Parameters.AddWithValue("@date", orderDate);
                    cmdOrder.Parameters.AddWithValue("@type", orderType);
                    object tableValue = orderType == "Dining" ? (object)tableNumber : DBNull.Value;
                    cmdOrder.Parameters.AddWithValue("@table", tableValue);
                    cmdOrder.Parameters.AddWithValue("@total", totalAmount);

                    int orderId = (int)cmdOrder.ExecuteScalar();

                    // Save order items
                    foreach (OrderItem item in lstOrder.Items)
                    {
                        SqlCommand cmdItem = new SqlCommand(
                            "INSERT INTO OrderDetails (OrderID, DishID, DishName, Price) " +
                            "VALUES (@orderId, @dishId, @dishName, @price)",
                            con, transaction);

                        cmdItem.Parameters.AddWithValue("@orderId", orderId);
                        cmdItem.Parameters.AddWithValue("@dishId", item.DishID);
                        cmdItem.Parameters.AddWithValue("@dishName", item.DishName);
                        cmdItem.Parameters.AddWithValue("@price", item.Price);
                        cmdItem.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    // Prepare receipt
                    string receipt = "=== Restaurant Receipt ===\n";
                    receipt += $"Date: {orderDate:yyyy-MM-dd HH:mm:ss}\n";
                    receipt += $"Table No: {tableNoText}\n";
                    receipt += $"Order Type: {orderType}\n\nItems:\n";

                    foreach (OrderItem item in lstOrder.Items)
                        receipt += $"{item.DishName} - Rs.{item.Price:0.00}\n";

                    receipt += $"\nTOTAL: Rs.{totalAmount:0.00}\n";
                    receipt += "=========================\n";

                    // Save receipt file
                    using (SaveFileDialog sfd = new SaveFileDialog())
                    {
                        sfd.Filter = "Text File|*.txt";
                        sfd.FileName = $"Receipt_Table{tableNoText}_{DateTime.Now:yyyyMMdd_HHmm}.txt";

                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            File.WriteAllText(sfd.FileName, receipt);
                            MessageBox.Show("Order saved and receipt downloaded successfully!", "Success",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }

                    // Clear order
                    lstOrder.Items.Clear();
                    totalAmount = 0;
                    lblTotal.Text = "Total Price: Rs.0.00";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error saving order: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
