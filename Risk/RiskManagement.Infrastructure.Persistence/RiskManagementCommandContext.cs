using RiskManagement.Domain.ConsequenceAgg;
using RiskManagement.Domain.ProbabilityAgg;
using RiskManagement.Domain.RiskTypeAgg;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement;
public sealed class RiskManagementCommandContext(DbContextOptions<RiskManagementCommandContext> options) : DbContext(options)
{
    public DbSet<RiskType> RiskTypes => Set<RiskType>();
    public DbSet<Probability> Probabilities => Set<Probability>();
    public DbSet<Consequence> Consequences => Set<Consequence>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(RiskManagementCommandContext).Assembly);
        base.OnModelCreating(builder);
    }
}
