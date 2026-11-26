namespace Laboratorio14A.DTO.Response;

public record CustomerSearchResponse(int Id, string FirstName, string LastName, string DocumentNumber);
public record InvoiceSearchResponse(int Id, string InvoiceNumber, DateTime Date, decimal Total,
    CustomerSearchResponse Customer);
public record InvoiceDetailResponse(int Id, int IdProduct, string ProductName, int Amount, decimal Price, decimal SubTotal);
