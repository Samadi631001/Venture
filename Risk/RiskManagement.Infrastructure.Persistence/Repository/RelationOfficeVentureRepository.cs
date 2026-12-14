// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.RelationOfficeVentureAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class RelationOfficeVentureRepository(DbContext commandContext) : BaseRepository<int, RelationOfficeVenture>(commandContext), IRelationOfficeVentureRepository;
