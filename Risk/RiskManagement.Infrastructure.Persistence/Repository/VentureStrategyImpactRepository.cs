// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.VentureStrategyImpactAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class VentureStrategyImpactRepository(DbContext commandContext) : BaseRepository<int, VentureStrategyImpact>(commandContext), IVentureStrategyImpactRepository;
