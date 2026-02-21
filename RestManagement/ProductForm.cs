using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class ProductForm : Form
    {
      
        private int selectedDishId = -1;

        public ProductForm()
        {
            InitializeComponent();
            AttachButtonEvents();
            LoadCategories();
            LoadDishes();
        }

        private void AttachButtonEvents()
        {
           
        }

        // DB Load Methods
        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT CategoryName FROM Categories", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cmbCategory.Items.Add(reader["CategoryName"].ToString());
                }
            }
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        }

        private void LoadDishes()
        {
            flowDishes.Controls.Clear();
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Menu", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    int dishId = Convert.ToInt32(reader["DishID"]);
                    string name = reader["DishName"].ToString();
                    string category = reader["Category"].ToString();
                    decimal price = Convert.ToDecimal(reader["Price"]);
                    bool avail = Convert.ToBoolean(reader["IsAvailable"]);
                    Image img = null;
                    if (reader["Image"] != DBNull.Value)
                    {
                        byte[] bytes = (byte[])reader["Image"];
                        using (MemoryStream ms = new MemoryStream(bytes))
                            img = Image.FromStream(ms);
                    }

                    // Create card
                    Panel card = new Panel { Width = 180, Height = 220, Margin = new Padding(10), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Cursor = Cursors.Hand, Tag = dishId };
                    PictureBox pic = new PictureBox { Size = new Size(180, 120), Dock = DockStyle.Top, SizeMode = PictureBoxSizeMode.StretchImage, Image = img ?? null, BackColor = img == null ? Color.LightGray : Color.Transparent };
                    Label lblName = new Label { Text = name, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
                    Label lblPrice = new Label { Text = $"Rs.{price:0.00}", TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top, Height = 25, Font = new Font("Segoe UI", 11, FontStyle.Regular) };
                    Label lblAvail = new Label { Text = avail ? "Available" : "Not Available", TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top, Height = 25, ForeColor = avail ? Color.Green : Color.Red, Font = new Font("Segoe UI", 10, FontStyle.Italic) };

                    card.Controls.Add(lblAvail);
                    card.Controls.Add(lblPrice);
                    card.Controls.Add(lblName);
                    card.Controls.Add(pic);

                    AttachClickEvent(card, dishId, name, price, category, avail, img);
                    flowDishes.Controls.Add(card);
                }
            }
        }

        private void AttachClickEvent(Control ctrl, int dishId, string name, decimal price, string category, bool avail, Image img)
        {
            ctrl.Click += (s, e) =>
            {
                selectedDishId = dishId;
                txtDishName.Text = name;
                txtPrice.Text = price.ToString("0.00");
                cmbCategory.SelectedItem = category;
                chkAvailable.Checked = avail;
                picDish.Image = img;
            };
            foreach (Control child in ctrl.Controls)
                AttachClickEvent(child, dishId, name, price, category, avail, img);
        }

        // Button Handlers
        private void BtnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png" };
            if (ofd.ShowDialog() == DialogResult.OK)
                picDish.Image = Image.FromFile(ofd.FileName);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDishName.Text)) { MessageBox.Show("Enter dish name."); return; }
            byte[] imgBytes = picDish.Image != null ? ImageToBytes(picDish.Image) : null;

            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Menu (DishName, Category, Price, IsAvailable, Image) VALUES (@name,@cat,@price,@avail,@img)", con);
                cmd.Parameters.AddWithValue("@name", txtDishName.Text);
                cmd.Parameters.AddWithValue("@cat", cmbCategory.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@avail", chkAvailable.Checked);
                cmd.Parameters.AddWithValue("@img", imgBytes ?? (object)DBNull.Value);
                cmd.ExecuteNonQuery();
            }
            LoadDishes();
            ClearInputs();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedDishId == -1) { MessageBox.Show("Select dish to edit."); return; }
            byte[] imgBytes = picDish.Image != null ? ImageToBytes(picDish.Image) : null;

            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Menu SET DishName=@name, Category=@cat, Price=@price, IsAvailable=@avail, Image=@img WHERE DishID=@id", con);
                cmd.Parameters.AddWithValue("@name", txtDishName.Text);
                cmd.Parameters.AddWithValue("@cat", cmbCategory.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@avail", chkAvailable.Checked);
                cmd.Parameters.AddWithValue("@img", imgBytes ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@id", selectedDishId);
                cmd.ExecuteNonQuery();
            }

            // Update the existing card instead of reloading all
            foreach (Panel card in flowDishes.Controls)
            {
                if (card.Tag != null && (int)card.Tag == selectedDishId)
                {
                    foreach (Control ctrl in card.Controls)
                    {
                        if (ctrl is Label lbl)
                        {
                            if (lbl.Text.StartsWith("Rs.")) lbl.Text = $"Rs.{txtPrice.Text}";
                            if (lbl.Text == "Available" || lbl.Text == "Not Available")
                            {
                                lbl.Text = chkAvailable.Checked ? "Available" : "Not Available";
                                lbl.ForeColor = chkAvailable.Checked ? Color.Green : Color.Red;
                            }
                            if (lbl.Text == txtDishName.Text) lbl.Text = txtDishName.Text; // optional
                        }
                        if (ctrl is PictureBox pic) pic.Image = picDish.Image;
                    }
                    break;
                }
            }

            ClearInputs();
        }


        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedDishId == -1) { MessageBox.Show("Select dish to delete."); return; }

            if (MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Menu WHERE DishID=@id", con);
                    cmd.Parameters.AddWithValue("@id", selectedDishId);
                    cmd.ExecuteNonQuery();
                }
                LoadDishes();
                ClearInputs();
            }
        }

        private byte[] ImageToBytes(Image img)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void ClearInputs()
        {
            txtDishName.Clear();
            txtPrice.Clear();
            chkAvailable.Checked = false;
            picDish.Image = null;
            selectedDishId = -1;
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {

        }

        private void ProductForm_Load_1(object sender, EventArgs e)
        {

        }

        private void picDish_Click(object sender, EventArgs e)
        {

        }

       

        

       


        private void picDish_Click_1(object sender, EventArgs e)
        {

        }

        private void ProductForm_Load_2(object sender, EventArgs e)
        {

        }

       

       

       

      

        private void flowDishes_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void txtDishName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblCategory_Click(object sender, EventArgs e)
        {

        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblPrice_Click(object sender, EventArgs e)
        {

        }

        private void chkAvailable_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
