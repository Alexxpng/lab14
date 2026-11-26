using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Laboratorio14A;

public class Product
{
    [Column("idProducts")] public int Id { get; set; }
    [MaxLength(45)] public required string Name { get; set; }
    public decimal Price { get; set; }
}
