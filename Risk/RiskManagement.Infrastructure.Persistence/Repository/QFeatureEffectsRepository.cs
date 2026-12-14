// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.QFeatureEffectsAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class QFeatureEffectsRepository(DbContext commandContext) : BaseRepository<int, QFeatureEffects>(commandContext), IQFeatureEffectsRepository;
