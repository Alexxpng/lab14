using System.ComponentModel.DataAnnotations;

namespace Laboratorio14A.DTO.Request;

public record IdRequest([Range(1, int.MaxValue)] int Id);
public record ProductRequest([Required, StringLength(45)] string Name,
    [Required, Range(typeof(decimal), "0", "79228162514264337593543950335")] decimal? Price);
public record ProductPriceRequest([Range(1, int.MaxValue)] int Id,
    [Required, Range(typeof(decimal), "0", "79228162514264337593543950335")] decimal? Precio,
    [StringLength(45)] string? LastName);
public record CustomerRequest([Required, StringLength(45)] string FirstName,
    [Required, StringLength(45)] string LastName, [Required, StringLength(45)] string DocumentNumber);
public record CustomerDocumentRequest([Range(1, int.MaxValue)] int Id,
    [Required, StringLength(45)] string DocumentNumber, [Required, EmailAddress, StringLength(254)] string Email);
public record InvoiceData([Required] DateTime? Date, [Required, StringLength(45)] string InvoiceNumber,
    [Required, Range(typeof(decimal), "0", "79228162514264337593543950335")] decimal? Total);
public record InvoiceRequest([Range(1, int.MaxValue)] int IdCustomer,
    [Required] DateTime? Date, [Required, StringLength(45)] string InvoiceNumber,
    [Required, Range(typeof(decimal), "0", "79228162514264337593543950335")] decimal? Total);
public record InvoiceListRequest([Range(1, int.MaxValue)] int IdCliente,
    [Required, MinLength(1)] List<InvoiceData> Invoices);
public record DetailData([Range(1, int.MaxValue)] int IdProduct, [Range(1, int.MaxValue)] int Amount,
    [Required, Range(typeof(decimal), "0", "79228162514264337593543950335")] decimal? Price,
    [Required, Range(typeof(decimal), "0", "79228162514264337593543950335")] decimal? SubTotal);
public record DetailListRequest([Range(1, int.MaxValue)] int IdInvoice,
    [Required, MinLength(1)] List<DetailData> Details);
