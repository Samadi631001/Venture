// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.RiskTypeInsideAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class RiskTypeInsideRepository(DbContext commandContext) : BaseRepository<int, RiskTypeInside>(commandContext), IRiskTypeInsideRepository;
