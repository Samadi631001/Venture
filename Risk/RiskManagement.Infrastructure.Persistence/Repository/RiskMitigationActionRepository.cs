// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.RiskMitigationActionAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class RiskMitigationActionRepository(DbContext commandContext) : BaseRepository<int, RiskMitigationAction>(commandContext), IRiskMitigationActionRepository;
