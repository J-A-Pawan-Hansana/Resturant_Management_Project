using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class DishCardControl : UserControl
    {
        public int DishID { get; private set; }
        public string DishNameText { get; private set; }
        public decimal DishPrice { get; private set; }

        // Event to notify MenuForm when item is added
        public event EventHandler<OrderItem> OnAddToOrder;

        public DishCardControl()
        {
            InitializeComponent();
        }

        // Set up the dish card
        public void SetDish(string name, decimal price, int dishId, Image image, bool available = true)
        {
            DishID = dishId;
            DishNameText = name;
            DishPrice = price;

            lblName.Text = name;
            lblPrice.Text = $"Rs.{price:0.00}";
            picDish.Image = image ?? null;
            btnAdd.Enabled = available;

            nudQty.Value = 1; // Default quantity
        }

        // When "Add" button clicked
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (nudQty.Value <= 0) return;

            var orderItem = new OrderItem
            {
                DishID = DishID,
                DishName = DishNameText,
                Price = DishPrice * nudQty.Value, // total price for selected quantity
                Quantity = (int)nudQty.Value
            };

            OnAddToOrder?.Invoke(this, orderItem);
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }


        private void nudQty_ValueChanged(object sender, EventArgs e)
        {

        }

        private void picDish_Click(object sender, EventArgs e)
        {

        }
    }
}
