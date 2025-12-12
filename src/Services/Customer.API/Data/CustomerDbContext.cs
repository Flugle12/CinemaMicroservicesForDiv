using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Customer.API.Data;

public class CustomerDbContext : DbContext
{
    public CustomerDbContext(DbContextOptions<CustomerDbContext> options) : base(options)
    {

    }

    public DbSet<Models.Customer> Customers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Models.Customer>()
            .HasIndex(c => c.Email)
            .IsUnique();

        modelBuilder.Entity<Models.Customer>()
            .HasIndex(c => c.PhoneNumber)
            .IsUnique();
    }
}
