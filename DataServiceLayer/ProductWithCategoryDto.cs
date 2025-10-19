namespace Assignment4
{
    public class ProductWithCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double UnitPrice { get; set; }
        public string QuantityPerUnit { get; set; }
        public int UnitsInStock { get; set; }
        public string CategoryName { get; set; }
    }
}