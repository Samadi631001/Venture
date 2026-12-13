using Microsoft.EntityFrameworkCore;
namespace RiskManagement;
public sealed class RiskManagementQueryContext(DbContextOptions<RiskManagementQueryContext> options) : DbContext(options)
{
    public DbSet<RiskTypeEntity> RiskTypes => Set<RiskTypeEntity>();
    public DbSet<ProbabilityEntity> Probabilities => Set<ProbabilityEntity>();
    public DbSet<ConsequenceEntity> Consequences => Set<ConsequenceEntity>();
    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    public override int SaveChanges(bool acceptAllChangesOnSuccess) => throw new NotSupportedException();
    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken ct = default)
        => throw new NotSupportedException();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(RiskManagementQueryContext).Assembly);
        base.OnModelCreating(builder);
    }
}
