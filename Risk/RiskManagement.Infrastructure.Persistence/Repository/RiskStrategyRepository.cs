// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.RiskStrategyAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class RiskStrategyRepository(DbContext commandContext) : BaseRepository<int, RiskStrategy>(commandContext), IRiskStrategyRepository;
