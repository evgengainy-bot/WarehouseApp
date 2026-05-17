namespace MyWarehouse.Models
{
    public class OrderItem
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtMoment { get; set; }

        public OrderItem()
        {
            Product = new Product();
        }

        public OrderItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
            PriceAtMoment = product.Price;
        }
    }
}