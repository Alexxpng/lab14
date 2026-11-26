using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Laboratorio14A;

public class Customer
{
    [Column("idCustomers")] public int Id { get; set; }
    [MaxLength(45)] public required string FirstName { get; set; }
    [MaxLength(45)] public required string LastName { get; set; }
    [MaxLength(45)] public required string DocumentNumber { get; set; }
    [MaxLength(254)] public string? Email { get; set; }
}

public class Product
{
    [Column("idProducts")] public int Id { get; set; }
    [MaxLength(45)] public required string Name { get; set; }
    public decimal Price { get; set; }
}

public class Invoice
{
    [Column("idInvoices")] public int Id { get; set; }
    [Column("Customers_idCustomers")] public int IdCustomer { get; set; }
    public DateTime Date { get; set; }
    [MaxLength(45)] public required string InvoiceNumber { get; set; }
    public decimal Total { get; set; }
}

public class Detail
{
    [Column("idDetails")] public int Id { get; set; }
    [Column("Products_idProducts")] public int IdProduct { get; set; }
    [Column("Invoices_idInvoices")] public int IdInvoice { get; set; }
    public int Amount { get; set; }
    public decimal Price { get; set; }
    public decimal SubTotal { get; set; }
}
