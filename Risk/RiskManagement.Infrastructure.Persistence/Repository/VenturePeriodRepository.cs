// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.VenturePeriodAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class VenturePeriodRepository(DbContext commandContext) : BaseRepository<int, VenturePeriod>(commandContext), IVenturePeriodRepository;
