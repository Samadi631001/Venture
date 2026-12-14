// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.VentureProbabilityAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class VentureProbabilityRepository(DbContext commandContext) : BaseRepository<int, VentureProbability>(commandContext), IVentureProbabilityRepository;
