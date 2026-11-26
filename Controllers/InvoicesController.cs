using Laboratorio14A.DTO.Request;
using Laboratorio14A.DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio14A;

[ApiController]
[Route("api/invoices")]
public class InvoicesController(LabContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string q, CancellationToken cancellationToken)
    {
        var term = LabContext.SearchText(q);
        if (term.Length == 0) return BadRequest("Indica el nombre del cliente, su documento o el número de factura.");

        var invoices = await (
            from invoice in db.Invoices.AsNoTracking()
            join customer in db.Customers.AsNoTracking() on invoice.IdCustomer equals customer.Id
            where LabContext.SearchText(customer.FirstName + " " + customer.LastName).Contains(term)
                || LabContext.SearchText(customer.DocumentNumber).Contains(term)
                || LabContext.SearchText(invoice.InvoiceNumber).Contains(term)
            orderby invoice.Date descending, invoice.Id descending
            select new InvoiceSearchResponse(invoice.Id, invoice.InvoiceNumber, invoice.Date, invoice.Total,
                new CustomerSearchResponse(customer.Id, customer.FirstName, customer.LastName, customer.DocumentNumber))
            ).ToListAsync(cancellationToken);
        return Ok(invoices);
    }

    [HttpGet("{id:int}/details")]
    public async Task<IActionResult> GetDetails(int id, CancellationToken cancellationToken)
    {
        if (!await db.Invoices.AnyAsync(invoice => invoice.Id == id, cancellationToken))
            return NotFound();

        var details = await (
            from detail in db.Details.AsNoTracking()
            join product in db.Products.AsNoTracking() on detail.IdProduct equals product.Id
            where detail.IdInvoice == id
            orderby detail.Id
            select new InvoiceDetailResponse(detail.Id, detail.IdProduct, product.Name, detail.Amount,
                detail.Price, detail.SubTotal)
        ).ToListAsync(cancellationToken);
        return Ok(details);
    }

    [HttpPost]
    public Task<IActionResult> Insert(InvoiceRequest request) =>
        InsertInvoices(request.IdCustomer,
            [new InvoiceData(request.Date, request.InvoiceNumber, request.Total)], single: true);

    [HttpPost("batch")]
    public Task<IActionResult> InsertBatch(InvoiceListRequest request) =>
        InsertInvoices(request.IdCliente, request.Invoices, single: false);

    [HttpPost("details")]
    public async Task<IActionResult> InsertDetails(DetailListRequest request)
    {
        if (request.Details.Any(detail => detail is null))
            return BadRequest("La lista contiene detalles nulos.");
        if (!await db.Invoices.AnyAsync(invoice => invoice.Id == request.IdInvoice)) return NotFound();
        var productIds = request.Details.Select(detail => detail.IdProduct).Distinct().ToArray();
        if (await db.Products.CountAsync(product => productIds.Contains(product.Id)) != productIds.Length)
            return NotFound("Al menos un producto no existe.");

        var details = request.Details.Select(detail => new Detail
        {
            IdInvoice = request.IdInvoice,
            IdProduct = detail.IdProduct,
            Amount = detail.Amount,
            Price = detail.Price!.Value,
            SubTotal = detail.SubTotal!.Value
        }).ToList();
        db.Details.AddRange(details);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict("No se pudieron guardar los detalles."); }
        return StatusCode(201, details);
    }

    private async Task<IActionResult> InsertInvoices(int idCustomer, IEnumerable<InvoiceData> items, bool single)
    {
        if (items.Any(item => item is null)) return BadRequest("La lista contiene facturas nulas.");
        if (!await db.Customers.AnyAsync(customer => customer.Id == idCustomer)) return NotFound();
        var invoices = items.Select(item => new Invoice
        {
            IdCustomer = idCustomer,
            Date = item.Date!.Value,
            InvoiceNumber = item.InvoiceNumber,
            Total = item.Total!.Value
        }).ToList();
        db.Invoices.AddRange(invoices);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict("No se pudieron guardar las facturas."); }
        return StatusCode(201, single ? (object)invoices[0] : invoices);
    }
}
