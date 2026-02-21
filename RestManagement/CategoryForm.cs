using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class CategoryForm : Form
    {
       

        public CategoryForm()
        {
            InitializeComponent();   // ✅ Purely UI setup
        }

        private void CategoryForm_Load(object sender, EventArgs e)
        {
            LoadCategories();   // ✅ Runtime DB load AFTER form is created
        }

        private void LoadCategories()
        {
            flowLayoutPanelCategories.Controls.Clear();

            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT CategoryID, CategoryName, Image FROM Categories", con);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["CategoryID"]);
                    string name = reader["CategoryName"].ToString();

                    PictureBox pic = new PictureBox
                    {
                        Size = new Size(150, 150),
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        Cursor = Cursors.Hand,
                        Margin = new Padding(10)
                    };

                    if (reader["Image"] != DBNull.Value)
                    {
                        byte[] bytes = (byte[])reader["Image"];
                        using (MemoryStream ms = new MemoryStream(bytes))
                            pic.Image = Image.FromStream(ms);
                    }
                    else
                    {
                        pic.BackColor = Color.LightGray;
                    }

                    Label lbl = new Label
                    {
                        Text = name,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Bottom,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold)
                    };

                    Panel panel = new Panel { Width = 150, Height = 180 };
                    panel.Controls.Add(pic);
                    panel.Controls.Add(lbl);

                    pic.Click += (s, e) =>
                    {
                        txtCategoryName.Text = name;
                        picCategory.Image = pic.Image;
                        picCategory.Tag = id;
                    };

                    flowLayoutPanelCategories.Controls.Add(panel);
                }
            }
        }

        private void BtnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
                picCategory.Image = Image.FromFile(ofd.FileName);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCategoryName.Text))
            {
                MessageBox.Show("Enter category name.");
                return;
            }

            byte[] imgBytes = null;
            if (picCategory.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    picCategory.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    imgBytes = ms.ToArray();
                }
            }

            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Categories (CategoryName, Image) VALUES (@name,@img)", con);
                cmd.Parameters.AddWithValue("@name", txtCategoryName.Text);
                cmd.Parameters.AddWithValue("@img", imgBytes ?? (object)DBNull.Value);
                cmd.ExecuteNonQuery();
            }
            LoadCategories();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (picCategory.Tag == null)
            {
                MessageBox.Show("Select category to edit.");
                return;
            }

            int id = Convert.ToInt32(picCategory.Tag);
            byte[] imgBytes = null;
            if (picCategory.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    picCategory.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    imgBytes = ms.ToArray();
                }
            }

            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Categories SET CategoryName=@name, Image=@img WHERE CategoryID=@id", con);
                cmd.Parameters.AddWithValue("@name", txtCategoryName.Text);
                cmd.Parameters.AddWithValue("@img", imgBytes ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            LoadCategories();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (picCategory.Tag == null)
            {
                MessageBox.Show("Select category to delete.");
                return;
            }

            int id = Convert.ToInt32(picCategory.Tag);
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Categories WHERE CategoryID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            txtCategoryName.Clear();
            picCategory.Image = null;
            picCategory.Tag = null;
            LoadCategories();
        }

        private void picCategory_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanelCategories_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void txtCategoryName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
