// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvironmentalEffectAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvironmentalEffectRepository(DbContext commandContext) : BaseRepository<int, EnvironmentalEffect>(commandContext), IEnvironmentalEffectRepository;
