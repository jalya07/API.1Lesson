using Microsoft.AspNetCore.Mvc;
using WebApplication4.Data;

namespace WebApplication4.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController(AppDbContext appDbContext) : Controller
{
    public IActionResult Index()
    {
        var categories = appDbContext.Category.ToList();
        return Ok(categories);
    }
}