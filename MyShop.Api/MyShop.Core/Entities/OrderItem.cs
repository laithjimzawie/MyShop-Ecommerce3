namespace MyShop.Core.Entities
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }  // PK
        public int OrderId { get; set; }      // FK → Order
        public int ProductId { get; set; }    // FK → Product

        public int Quantity { get; set; } = 1;
        public decimal PriceAtPurchase { get; set; }  // مثل Price Snapshot وقت الشراء

        public Order Order { get; set; }
        public Product Product { get; set; }
    }
}
