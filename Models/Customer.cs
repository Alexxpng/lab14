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
