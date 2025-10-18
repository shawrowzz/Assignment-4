namespace Assignment4
{
    public class OrderDetails
    {
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public double UnitPrice { get; set; }
        public short Quantity { get; set; }
        public float Discount { get; set; }
    }
}