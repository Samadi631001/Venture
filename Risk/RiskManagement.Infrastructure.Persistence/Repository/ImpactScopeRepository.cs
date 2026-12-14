// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.ImpactScopeAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class ImpactScopeRepository(DbContext commandContext) : BaseRepository<int, ImpactScope>(commandContext), IImpactScopeRepository;
