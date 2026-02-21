namespace RestaurantManagement
{
    public static class DatabaseConfig
    {
        // Centralized connection string
        public static string ConnectionString { get; } =
            @"Server=DESKTOP-T5L1TFU\SQLEXPRESS;Database=RestaurantDB;Trusted_Connection=True;";
    }
}
