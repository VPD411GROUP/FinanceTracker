using Microsoft.EntityFrameworkCore;
using FinanceTracker.Domain.Entities;

namespace FinanceTracker.Infrastucture.Context;

public class FinanceDbContext : DbContext
{
    public FinanceDbContext(DbContextOptions<FinanceDbContext> options) : base(options) { }

    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Transactions)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Существующие данные
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Salary", Type = Domain.Enums.TransactionType.Income },
            new Category { Id = 2, Name = "Transport", Type = Domain.Enums.TransactionType.Expense }
            );

        // Индексы
        modelBuilder.Entity<Transaction>()
            .HasIndex(t => t.Type);
        
        modelBuilder.Entity<Transaction>()
            .HasIndex(t => t.CategoryId);
        
    }
}