// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.RelationPersVentureAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class RelationPersVentureRepository(DbContext commandContext) : BaseRepository<int, RelationPersVenture>(commandContext), IRelationPersVentureRepository;
