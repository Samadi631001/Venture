// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.ForceRiskAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class ForceRiskRepository(DbContext commandContext) : BaseRepository<int, ForceRisk>(commandContext), IForceRiskRepository;
