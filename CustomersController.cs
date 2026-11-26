using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio14A;

[ApiController]
[Route("api/customers")]
public class CustomersController(LabContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Insert(CustomerRequest request)
    {
        var customer = new Customer
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            DocumentNumber = request.DocumentNumber
        };
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return StatusCode(201, customer);
    }

    [HttpPatch("document")]
    public async Task<IActionResult> UpdateDocument(CustomerDocumentRequest request)
    {
        var customer = await db.Customers.FindAsync(request.Id);
        if (customer is null) return NotFound();
        customer.DocumentNumber = request.DocumentNumber;
        customer.Email = request.Email;
        await db.SaveChangesAsync();
        return Ok(customer);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(IdRequest request)
    {
        var customer = await db.Customers.FindAsync(request.Id);
        if (customer is null) return NotFound();
        if (await db.Invoices.AnyAsync(invoice => invoice.IdCustomer == request.Id))
            return Conflict("El cliente tiene facturas asociadas.");
        db.Customers.Remove(customer);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict("No se pudo eliminar el cliente."); }
        return NoContent();
    }
}
