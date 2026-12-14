// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.StraImpactItemAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class StraImpactItemRepository(DbContext commandContext) : BaseRepository<int, StraImpactItem>(commandContext), IStraImpactItemRepository;
