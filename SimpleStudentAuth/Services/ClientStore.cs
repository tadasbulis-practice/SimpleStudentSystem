using Microsoft.EntityFrameworkCore;
using SimpleStudentAuth.Configuration;
using SimpleStudentAuth.Data;
using SimpleStudentAuth.Models;

namespace SimpleStudentAuth.Services;

/// <summary>Where registered clients are kept. The token endpoint does not know it is a SQL Server database.</summary>
public interface IClientStore
{
    Task<Client?> FindAsync(string clientId, CancellationToken cancellationToken = default);

    /// <summary>Creates or updates the development clients from appsettings.json.</summary>
    Task SeedAsync(IEnumerable<ClientSeed> clients, CancellationToken cancellationToken = default);
}

/// <summary><see cref="IClientStore"/> with Entity Framework Core (database AuthDb).</summary>
public sealed class EfClientStore(AuthDbContext db, ISecretHasher hasher) : IClientStore
{
    public Task<Client?> FindAsync(string clientId, CancellationToken cancellationToken = default) =>
        db.Clients.AsNoTracking().FirstOrDefaultAsync(c => c.ClientId == clientId, cancellationToken);

    public async Task SeedAsync(IEnumerable<ClientSeed> clients, CancellationToken cancellationToken = default)
    {
        foreach (var seed in clients.Where(c => !string.IsNullOrWhiteSpace(c.ClientId)))
        {
            var client = await db.Clients.FirstOrDefaultAsync(c => c.ClientId == seed.ClientId, cancellationToken);
            if (client is null)
            {
                client = new Client { ClientId = seed.ClientId };
                db.Clients.Add(client);
            }

            // Re-hash only when the secret changed, so the stored salt stays stable between restarts
            if (string.IsNullOrEmpty(client.SecretHash) || !hasher.Verify(seed.Secret, client.SecretHash))
                client.SecretHash = hasher.Hash(seed.Secret);

            client.DisplayName = seed.DisplayName;
            client.AllowedScopes = string.Join(' ', seed.Scopes);
            client.Enabled = true;
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
