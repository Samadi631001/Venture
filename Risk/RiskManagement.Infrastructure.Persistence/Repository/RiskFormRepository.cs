// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.RiskFormAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class RiskFormRepository(DbContext commandContext) : BaseRepository<int, RiskForm>(commandContext), IRiskFormRepository;
