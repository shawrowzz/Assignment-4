using Microsoft.AspNetCore.Mvc;
using System.Linq;
using WebServiceLayer.Models;

namespace Assignment4.Controllers
{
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
            var products = _dataService.GetProductByCategory(categoryId);
            if (products == null || !products.Any())
                return NotFound();

            return Ok(products);
        }

        [HttpGet]
        public IActionResult GetProductsByNameQuery([FromQuery] string name)
        {
            if (string.IsNullOrEmpty(name))
                return BadRequest("Name parameter is required");

            var products = _dataService.GetProductByName(name);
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
                    Name = product.Category?.Name,
                    Description = product.Category?.Description,
                    Url = GetUrl("GetCategory", new { id = product.Category?.Id })
                }
            };
        }

        private string? GetUrl(string routeName, object values)
        {
            return _linkGenerator.GetUriByName(HttpContext, routeName, values);
        }
    }
}