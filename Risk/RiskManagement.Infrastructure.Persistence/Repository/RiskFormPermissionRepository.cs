// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.RiskFormPermissionAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class RiskFormPermissionRepository(DbContext commandContext) : BaseRepository<int, RiskFormPermission>(commandContext), IRiskFormPermissionRepository;
