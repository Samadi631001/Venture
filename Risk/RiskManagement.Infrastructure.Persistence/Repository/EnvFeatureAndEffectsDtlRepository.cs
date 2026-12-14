// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvFeatureAndEffectsDtlAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvFeatureAndEffectsDtlRepository(DbContext commandContext) : BaseRepository<int, EnvFeatureAndEffectsDtl>(commandContext), IEnvFeatureAndEffectsDtlRepository;
