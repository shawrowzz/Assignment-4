using Assignment4;
using Microsoft.AspNetCore.Mvc;

namespace Assignment4.Controllers;

[Route("api/products")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IDataService _dataService;
    private readonly LinkGenerator _linkGenerator;

    public ProductsController(IDataService dataService, LinkGenerator linkGenerator)
    {
        _dataService = dataService;
        _linkGenerator = linkGenerator;
    }

    [HttpGet("{id}", Name = nameof(GetProduct))]
    public IActionResult GetProduct(int id)
    {
        try
        {
            var product = _dataService.GetProduct(id);
            return Ok(CreateProductModel(product));
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }

    [HttpGet("category/{categoryId}")]
    public IActionResult GetProductsByCategory(int categoryId)
    {
        var products = _dataService.GetProductsByCategory(categoryId);
        if (products == null || !products.Any())
            return NotFound();

        var result = products.Select(p => new
        {
            Name = p.Name,
            CategoryName = p.Category.Name
        });
        return Ok(result);
    }

    [HttpGet("name/{substring}")]
    public IActionResult GetProductsByNameRoute(string substring)
    {
        var products = _dataService.GetProductsByName(substring);
        if (products == null || !products.Any())
            return NotFound();

        return Ok(products);
    }

    [HttpGet]
    public IActionResult GetProductsByNameQuery([FromQuery] string name)
    {
        if (string.IsNullOrEmpty(name))
            return BadRequest("Name parameter is required");

        var products = _dataService.GetProductsByName(name);
        if (products == null || !products.Any())
            return NotFound();

        return Ok(products);
    }

    private ProductModel CreateProductModel(Product product)
    {
        return new ProductModel
        {
            Url = GetUrl(nameof(GetProduct), new { id = product.Id }),
            Name = product.Name,
            UnitPrice = product.UnitPrice,
            QuantityPerUnit = product.QuantityPerUnit,
            UnitsInStock = product.UnitsInStock,
            Category = new CategoryModel
            {
                Name = product.Category.Name,
                Description = product.Category.Description,
                Url = GetUrl("GetCategory", new { id = product.Category.Id })
            }
        };
    }

    private string GetUrl(string routeName, object values)
    {
        return _linkGenerator.GetUriByName(HttpContext, routeName, values);
    }
}

public class ProductModel
{
    public string Url { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public double UnitPrice { get; set; }
    public string QuantityPerUnit { get; set; } = string.Empty;
    public int UnitsInStock { get; set; }
    public CategoryModel Category { get; set; } = new CategoryModel();
}

public class ProductListModel
{
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
}