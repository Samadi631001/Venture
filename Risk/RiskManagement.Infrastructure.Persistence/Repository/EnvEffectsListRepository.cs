// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvEffectsListAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvEffectsListRepository(DbContext commandContext) : BaseRepository<int, EnvEffectsList>(commandContext), IEnvEffectsListRepository;
