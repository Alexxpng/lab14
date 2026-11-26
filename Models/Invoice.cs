using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Laboratorio14A;

public class Invoice
{
    [Column("idInvoices")] public int Id { get; set; }
    [Column("Customers_idCustomers")] public int IdCustomer { get; set; }
    public DateTime Date { get; set; }
    [MaxLength(45)] public required string InvoiceNumber { get; set; }
    public decimal Total { get; set; }
}
