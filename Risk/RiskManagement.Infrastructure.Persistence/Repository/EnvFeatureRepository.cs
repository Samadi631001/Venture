// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvFeatureAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvFeatureRepository(DbContext commandContext) : BaseRepository<int, EnvFeature>(commandContext), IEnvFeatureRepository;
