using Laboratorio14A.DTO.Request;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio14A;

[ApiController]
[Route("api/products")]
public class ProductsController(LabContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string q, CancellationToken cancellationToken)
    {
        var term = LabContext.SearchText(q);
        if (term.Length == 0) return BadRequest("Indica el nombre del producto.");

        var products = await db.Products.AsNoTracking()
            .Where(product => LabContext.SearchText(product.Name).Contains(term))
            .OrderBy(product => product.Name).ThenBy(product => product.Id)
            .ToListAsync(cancellationToken);
        return Ok(products);
    }

    [HttpPost]
    public async Task<IActionResult> Insert(ProductRequest request)
    {
        var product = new Product { Name = request.Name, Price = request.Price!.Value };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return StatusCode(201, product);
    }

    [HttpPatch("price")]
    public async Task<IActionResult> UpdatePrice(ProductPriceRequest request)
    {
        var product = await db.Products.FindAsync(request.Id);
        if (product is null) return NotFound();
        product.Price = request.Precio!.Value;
        await db.SaveChangesAsync();
        return Ok(product);
    }

    [HttpDelete]
    public Task<IActionResult> Delete(IdRequest request) => DeleteProducts([request.Id]);

    [HttpDelete("batch")]
    public Task<IActionResult> DeleteBatch([FromBody, System.ComponentModel.DataAnnotations.MinLength(1)] List<IdRequest> products)
    {
        if (products.Count == 0 || products.Any(product => product is null))
            return Task.FromResult<IActionResult>(BadRequest("Envía una lista de productos con identificadores."));
        return DeleteProducts(products.Select(product => product.Id).Distinct().ToArray());
    }

    private async Task<IActionResult> DeleteProducts(int[] ids)
    {
        var products = await db.Products.Where(product => ids.Contains(product.Id)).ToListAsync();
        if (products.Count != ids.Length) return NotFound();
        if (await db.Details.AnyAsync(detail => ids.Contains(detail.IdProduct)))
            return Conflict("Hay productos asociados a detalles de factura.");
        db.Products.RemoveRange(products);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict("No se pudieron eliminar todos los productos."); }
        return NoContent();
    }
}
