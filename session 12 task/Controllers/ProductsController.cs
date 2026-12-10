using HomeTaskSession12.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HomeTaskSession12.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var products = await _db.Products
            .AsNoTracking()
            .OrderBy(product => product.Name)
            .ToListAsync(cancellationToken);

        return Ok(products);
    }

    [HttpGet("over-100")]
    public IActionResult GetProductsOver100Sql()
    {
        var query = _db.Products
            .Where(product => product.Price > 100)
            .OrderBy(product => product.Name);

        return Ok(new { sql = query.ToQueryString() });
    }
}
