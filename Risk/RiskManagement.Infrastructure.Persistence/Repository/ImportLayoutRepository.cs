// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.ImportLayoutAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class ImportLayoutRepository(DbContext commandContext) : BaseRepository<int, ImportLayout>(commandContext), IImportLayoutRepository;
