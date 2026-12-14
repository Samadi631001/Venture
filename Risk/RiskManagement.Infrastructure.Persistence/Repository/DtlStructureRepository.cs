// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.DtlStructureAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class DtlStructureRepository(DbContext commandContext) : BaseRepository<int, DtlStructure>(commandContext), IDtlStructureRepository;
