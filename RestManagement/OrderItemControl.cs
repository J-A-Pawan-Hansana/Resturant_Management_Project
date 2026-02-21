using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class OrderItemControl : UserControl
    {
        public int DishID { get; private set; }
        public string DishName => lblName.Text;
        public decimal Price { get; private set; }

        // Event to notify parent form when "Add" is clicked
        public event Action<OrderItem, int> AddToOrderClicked;

        public OrderItemControl()
        {
            InitializeComponent();
            btnAdd.Click += BtnAdd_Click;
        }

        // Set data at runtime but respect designer colors
        public void SetData(int id, string name, decimal price, Image img, bool available = true)
        {
            DishID = id;
            lblName.Text = name;
            Price = price;
            lblPrice.Text = $"Rs.{price:0.00}";
            picDish.Image = img;

            btnAdd.Enabled = available;
            this.BackColor = available ? Color.White : Color.LightGray;

            // Only change color if button is disabled
            if (!available)
                btnAdd.BackColor = Color.Gray;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            AddToOrderClicked?.Invoke(
                new OrderItem
                {
                    DishID = this.DishID,
                    DishName = this.DishName,
                    Price = this.Price * nudQty.Value
                },
                (int)nudQty.Value
            );
        }

        private void picDish_Click(object sender, EventArgs e)
        {

        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void lblPrice_Click(object sender, EventArgs e)
        {

        }

        private void nudQty_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
