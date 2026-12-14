// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.RiskFormAccessAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class RiskFormAccessRepository(DbContext commandContext) : BaseRepository<int, RiskFormAccess>(commandContext), IRiskFormAccessRepository;
