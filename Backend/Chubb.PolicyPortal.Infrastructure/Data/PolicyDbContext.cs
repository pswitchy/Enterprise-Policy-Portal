using Microsoft.EntityFrameworkCore;
using Chubb.PolicyPortal.Domain.Entities;

namespace Chubb.PolicyPortal.Infrastructure.Data;

public class PolicyDbContext : DbContext
{
    public PolicyDbContext(DbContextOptions<PolicyDbContext> options) : base(options)
    {
    }

    public DbSet<Policy> Policies { get; set; }
    public DbSet<PolicyHolder> PolicyHolders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurations
        modelBuilder.Entity<Policy>()
            .Property(p => p.PremiumAmount)
            .HasColumnType("decimal(18,2)");
        
        modelBuilder.Entity<Policy>()
            .Property(p => p.Status)
            .HasConversion<string>(); // Store Enum as string for readability

        modelBuilder.Entity<Policy>()
            .Property(p => p.Type)
            .HasConversion<string>();

        // Seed data (Optional for POC)
        modelBuilder.Entity<PolicyHolder>().HasData(
            new PolicyHolder { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", Phone="555-0100", Address="123 Main St" },
            new PolicyHolder { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", Phone = "555-0101", Address = "456 Oak Ave" }
        );

        modelBuilder.Entity<Policy>().HasData(
            new Policy { 
                Id = 1, 
                PolicyNumber = "POL-001", 
                Type = Domain.Enums.PolicyType.Auto, 
                Status = Domain.Enums.PolicyStatus.Active, 
                PremiumAmount = 500.00m, 
                StartDate = new DateTime(2025, 1, 1), 
                EndDate = new DateTime(2026, 1, 1), 
                PolicyHolderId = 1 
            }
        );
    }
}
