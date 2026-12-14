// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvironmentalAspectAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvironmentalAspectRepository(DbContext commandContext) : BaseRepository<int, EnvironmentalAspect>(commandContext), IEnvironmentalAspectRepository;
