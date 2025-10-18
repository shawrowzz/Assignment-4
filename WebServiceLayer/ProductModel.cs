namespace WebServiceLayer.Models;

public class ProductModel
{
    public string Url { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public double UnitPrice { get; set; }
    public string QuantityPerUnit { get; set; } = string.Empty;
    public int UnitsInStock { get; set; }
    public CategoryModel Category { get; set; } = new CategoryModel();
}