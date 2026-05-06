using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductAPI.Data;
using ProductAPI.Models;

namespace ProductAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ApplicationDbContext context, ILogger<ProductsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        _logger.LogInformation("Fetching all products");
        return await _context.Products.ToListAsync();
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        _logger.LogInformation($"Fetching product with id: {id}");
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            _logger.LogWarning($"Product with id {id} not found");
            return NotFound();
        }

        return product;
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(Product product)
    {
        _logger.LogInformation($"Creating new product: {product.Name}");
        
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            return BadRequest("Product name is required");
        }

        if (product.Price <= 0)
        {
            return BadRequest("Product price must be greater than zero");
        }

        product.CreatedAt = DateTime.UtcNow;
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Product created successfully with id: {product.Id}");
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    // PUT: api/products/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, Product product)
    {
        if (id != product.Id)
        {
            return BadRequest("Product id mismatch");
        }

        var existingProduct = await _context.Products.FindAsync(id);
        if (existingProduct == null)
        {
            _logger.LogWarning($"Product with id {id} not found for update");
            return NotFound();
        }

        _logger.LogInformation($"Updating product with id: {id}");

        if (string.IsNullOrWhiteSpace(product.Name))
        {
            return BadRequest("Product name is required");
        }

        if (product.Price <= 0)
        {
            return BadRequest("Product price must be greater than zero");
        }

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.Stock = product.Stock;

        _context.Products.Update(existingProduct);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Product with id {id} updated successfully");
        return NoContent();
    }

    // DELETE: api/products/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        _logger.LogInformation($"Deleting product with id: {id}");
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            _logger.LogWarning($"Product with id {id} not found for deletion");
            return NotFound();
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Product with id {id} deleted successfully");
        return NoContent();
    }
}
