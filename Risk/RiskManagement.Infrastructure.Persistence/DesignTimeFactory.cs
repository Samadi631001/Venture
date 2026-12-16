using RiskManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace RiskManagement;
public sealed class DesignTimeFactory : IDesignTimeDbContextFactory<RiskManagementCommandContext>
{
    public RiskManagementCommandContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Application")
            ?? Environment.GetEnvironmentVariable("ConnectionStrings__Risk")
            ?? throw new InvalidOperationException("Set ConnectionStrings__Application for EF tooling.");
        return new(new DbContextOptionsBuilder<RiskManagementCommandContext>().UseSqlServer(connection).Options);
    }
}
