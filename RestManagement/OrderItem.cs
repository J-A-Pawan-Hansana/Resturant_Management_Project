namespace RestaurantManagement
{
    public class OrderItem
    {
        public int DishID { get; set; }
        public string DishName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; } = 1; // Added Quantity

        public override string ToString() => $"{DishName} x{Quantity} - Rs.{Price:0.00}";
    }
}
