// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvFeatureAndEffectsHdrAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvFeatureAndEffectsHdrRepository(DbContext commandContext) : BaseRepository<int, EnvFeatureAndEffectsHdr>(commandContext), IEnvFeatureAndEffectsHdrRepository;
