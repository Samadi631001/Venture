// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.CompatibilityAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class CompatibilityRepository(DbContext commandContext) : BaseRepository<int, Compatibility>(commandContext), ICompatibilityRepository;
