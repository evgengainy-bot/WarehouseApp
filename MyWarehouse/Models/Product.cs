namespace MyWarehouse.Models
{
    public class Product
    {
        public static long ProductsCounter = 0;
        public long ProductId { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public decimal DiscountPercent { get; set; }
        public long WarehouseId { get; set; }

        public Product()
        {
            Article = "";
            Name = "";
            Unit = "";
        }

        public Product(string article, string name, string unit, decimal price, int stock, decimal discount, long warehouseId)
        {
            ProductId = ++ProductsCounter;
            Article = article;
            Name = name;
            Unit = unit;
            Price = price;
            StockQuantity = stock;
            DiscountPercent = discount;
            WarehouseId = warehouseId;
        }
    }
}