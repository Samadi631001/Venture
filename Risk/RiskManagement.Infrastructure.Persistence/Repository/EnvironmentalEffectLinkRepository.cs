// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvironmentalEffectLinkAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvironmentalEffectLinkRepository(DbContext commandContext) : BaseRepository<int, EnvironmentalEffectLink>(commandContext), IEnvironmentalEffectLinkRepository;
