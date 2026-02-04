using Microsoft.EntityFrameworkCore;

namespace BakaRoster.Infrastructure.DataConnector.Models;

/// <summary>
/// Read-only EF Core DbContext for Bakalari database.
/// </summary>
/// <remarks>
/// The Read-only behavior is not foolproof, using a read-only database user is recommended.
/// </remarks>
public partial class BakalariContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=10.168.2.5;Database=bakalari;User Id=sa;Password=Admin1234;TrustServerCertificate=True;");
        optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        throw new InvalidOperationException("This DbContext is read-only.");
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        throw new InvalidOperationException("This DbContext is read-only.");
    }
}
