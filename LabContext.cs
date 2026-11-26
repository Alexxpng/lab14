using System.Globalization;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio14A;

public class LabContext : DbContext
{
    public LabContext(DbContextOptions<LabContext> options) : base(options)
    {
        var connection = (SqliteConnection)Database.GetDbConnection();
        connection.CreateFunction<string, string>("search_text", SearchText, isDeterministic: true);
    }

    public static string SearchText(string value)
    {
        var text = value.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD)
            .Replace("n\u0303", "ñ", StringComparison.Ordinal);
        return string.Concat(text.Where(character =>
            CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark));
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Detail> Details => Set<Detail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDbFunction(typeof(LabContext).GetMethod(nameof(SearchText))!)
            .HasName("search_text");
        modelBuilder.Entity<Invoice>().HasOne<Customer>().WithMany()
            .HasForeignKey(invoice => invoice.IdCustomer).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Detail>().HasOne<Invoice>().WithMany()
            .HasForeignKey(detail => detail.IdInvoice).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Detail>().HasOne<Product>().WithMany()
            .HasForeignKey(detail => detail.IdProduct).OnDelete(DeleteBehavior.Restrict);
    }
}
