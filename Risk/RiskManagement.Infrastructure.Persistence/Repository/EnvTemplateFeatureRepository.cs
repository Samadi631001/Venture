// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvTemplateFeatureAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvTemplateFeatureRepository(DbContext commandContext) : BaseRepository<int, EnvTemplateFeature>(commandContext), IEnvTemplateFeatureRepository;
