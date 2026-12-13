using RiskManagement.Domain.ConsequenceAgg;
using RiskManagement.Domain.ProbabilityAgg;
using RiskManagement.Domain.RiskTypeAgg;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement;
public sealed partial class RiskManagementQueryContext(DbContextOptions<RiskManagementQueryContext> options, IPositionContext? position = null) : DbContext(options)
{
    public DbSet<RiskType> RiskTypes => Set<RiskType>();
    public DbSet<Probability> Probabilities => Set<Probability>();
    public DbSet<Consequence> Consequences => Set<Consequence>();
    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    public override int SaveChanges(bool acceptAllChangesOnSuccess) => throw new NotSupportedException();
    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken ct = default)
        => throw new NotSupportedException();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(RiskManagementQueryContext).Assembly);
        ConfigurePositions(builder);
        base.OnModelCreating(builder);
    }
}
