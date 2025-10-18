using Microsoft.AspNetCore.Mvc;

namespace Assignment4.Controllers;

[Route("api/categories")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly IDataService _dataService;
    private readonly LinkGenerator _linkGenerator;

    public CategoriesController(IDataService dataService, LinkGenerator linkGenerator)
    {
        _dataService = dataService;
        _linkGenerator = linkGenerator;
    }

    [HttpGet]
    public IActionResult GetCategories()
    {
        var categories = _dataService.GetCategories()
            .Select(CreateCategoryModel);
        return Ok(categories);
    }

    [HttpGet("{id}", Name = nameof(GetCategory))]
    public IActionResult GetCategory(int id)
    {
        try
        {
            var category = _dataService.GetCategory(id);
            return Ok(CreateCategoryModel(category));
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public IActionResult CreateCategory(CreateCategoryModel model)
    {
        var category = _dataService.CreateCategory(model.Name, model.Description);
        return Created(GetUrl(nameof(GetCategory), new { id = category.Id }), CreateCategoryModel(category));
    }

    [HttpPut("{id}")]
    public IActionResult UpdateCategory(int id, UpdateCategoryModel model)
    {
        if (!_dataService.UpdateCategory(id, model.Name, model.Description))
            return NotFound();

        return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteCategory(int id)
    {
        if (!_dataService.DeleteCategory(id))
            return NotFound();

        return Ok();
    }

    private CategoryModel CreateCategoryModel(Category category)
    {
        return new CategoryModel
        {
            Url = GetUrl(nameof(GetCategory), new { id = category.Id }),
            Name = category.Name,
            Description = category.Description
        };
    }

    private string GetUrl(string routeName, object values)
    {
        return _linkGenerator.GetUriByName(HttpContext, routeName, values);
    }
}


public class CategoryModel
{
    public string Url { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class CreateCategoryModel
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class UpdateCategoryModel
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}