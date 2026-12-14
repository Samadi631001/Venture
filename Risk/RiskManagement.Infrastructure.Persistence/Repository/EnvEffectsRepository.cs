// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvEffectsAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvEffectsRepository(DbContext commandContext) : BaseRepository<int, EnvEffects>(commandContext), IEnvEffectsRepository;
