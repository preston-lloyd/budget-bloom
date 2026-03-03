using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BudgetBloom.Domain.Entities;
using BudgetBloom.Infrastructure.Identity;

namespace BudgetBloom.Infrastructure;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> AppUsers { get; set; }
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<RecurringTransaction> RecurringTransactions { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Source> Sources { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(u => u.IdentityId)
            .HasPrincipalKey(a => a.Id);
            
        modelBuilder.Entity<User>()
            .HasIndex(u => u.IdentityId)
            .IsUnique();
    }
}