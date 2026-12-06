using Microsoft.EntityFrameworkCore;
using SimpleStudentAuth.Models;

namespace SimpleStudentAuth.Data;

/// <summary>Database "AuthDb" – separate from the API's "StudentDb": the services share nothing but the token format.</summary>
public class AuthDbContext(DbContextOptions<AuthDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var client = modelBuilder.Entity<Client>();
        client.HasIndex(c => c.ClientId).IsUnique();
        client.Property(c => c.ClientId).HasMaxLength(100).IsRequired();
        client.Property(c => c.SecretHash).HasMaxLength(200).IsRequired();
        client.Property(c => c.DisplayName).HasMaxLength(200);
        client.Property(c => c.AllowedScopes).HasMaxLength(500);
        client.Ignore(c => c.ScopeList);
    }
}
