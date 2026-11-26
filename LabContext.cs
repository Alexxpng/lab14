using Microsoft.EntityFrameworkCore;

namespace Laboratorio14A;

public class LabContext(DbContextOptions<LabContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Detail> Details => Set<Detail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Invoice>().HasOne<Customer>().WithMany()
            .HasForeignKey(invoice => invoice.IdCustomer).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Detail>().HasOne<Invoice>().WithMany()
            .HasForeignKey(detail => detail.IdInvoice).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Detail>().HasOne<Product>().WithMany()
            .HasForeignKey(detail => detail.IdProduct).OnDelete(DeleteBehavior.Restrict);
    }
}
