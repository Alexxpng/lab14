using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Laboratorio14A;

public class Detail
{
    [Column("idDetails")] public int Id { get; set; }
    [Column("Products_idProducts")] public int IdProduct { get; set; }
    [Column("Invoices_idInvoices")] public int IdInvoice { get; set; }
    public int Amount { get; set; }
    public decimal Price { get; set; }
    public decimal SubTotal { get; set; }
}
