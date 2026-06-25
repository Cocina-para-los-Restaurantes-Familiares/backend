using Microsoft.EntityFrameworkCore;
using U202222275.Platform.Dealership.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using U202222275.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using U202222275.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;

namespace U202222275.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>
///     Application database context
/// </summary>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        // Apply audit timestamp interceptor for all IAuditableEntity implementations
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Dealership Context
        builder.ApplyDealershipConfiguration();
        
        // General Naming Convention for the database objects
        builder.UseSnakeCaseNamingConvention();
    }
}