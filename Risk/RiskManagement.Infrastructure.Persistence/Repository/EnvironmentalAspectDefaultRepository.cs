// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvironmentalAspectDefaultAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvironmentalAspectDefaultRepository(DbContext commandContext) : BaseRepository<int, EnvironmentalAspectDefault>(commandContext), IEnvironmentalAspectDefaultRepository;
