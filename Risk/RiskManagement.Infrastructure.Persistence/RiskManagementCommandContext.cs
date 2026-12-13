using Microsoft.EntityFrameworkCore;
namespace RiskManagement;
public sealed class RiskManagementCommandContext(DbContextOptions<RiskManagementCommandContext> options) : DbContext(options)
{
    public DbSet<RiskTypeEntity> RiskTypes => Set<RiskTypeEntity>();
    public DbSet<ProbabilityEntity> Probabilities => Set<ProbabilityEntity>();
    public DbSet<ConsequenceEntity> Consequences => Set<ConsequenceEntity>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(RiskManagementCommandContext).Assembly);
        base.OnModelCreating(builder);
    }
}
