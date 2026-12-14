// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.StrategyImpactItemAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class StrategyImpactItemRepository(DbContext commandContext) : BaseRepository<int, StrategyImpactItem>(commandContext), IStrategyImpactItemRepository;
