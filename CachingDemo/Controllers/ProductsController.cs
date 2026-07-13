using CachingDemo.Models;
using CachingDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace CachingDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService service): ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var product = await service.GetByIdAsync(id);

        if (product is null)
            return NotFound();

        return Ok(product);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await service.GetAllAsync());
    }

    [HttpPut]
    public async Task<IActionResult> Update(Product product)
    {
        await service.UpdateAsync(product);

        return Ok();
    }
}