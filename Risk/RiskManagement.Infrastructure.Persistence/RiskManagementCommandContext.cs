using RiskManagement.Domain.ConsequenceAgg;
using RiskManagement.Domain.ProbabilityAgg;
using RiskManagement.Domain.RiskTypeAgg;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement;
public sealed partial class RiskManagementCommandContext(DbContextOptions<RiskManagementCommandContext> options, IPositionContext? position = null) : DbContext(options)
{
    public DbSet<RiskType> RiskTypes => Set<RiskType>();
    public DbSet<Probability> Probabilities => Set<Probability>();
    public DbSet<Consequence> Consequences => Set<Consequence>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(RiskManagementCommandContext).Assembly);
        ConfigurePositions(builder);
        base.OnModelCreating(builder);
    }
}
