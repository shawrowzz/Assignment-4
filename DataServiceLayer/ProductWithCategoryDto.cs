namespace Assignment4
{
    public class ProductWithCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double UnitPrice { get; set; }
        public string QuantityPerUnit { get; set; } = string.Empty;
        public int UnitsInStock { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}