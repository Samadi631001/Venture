// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvironmentalTemplateAspectAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvironmentalTemplateAspectRepository(DbContext commandContext) : BaseRepository<int, EnvironmentalTemplateAspect>(commandContext), IEnvironmentalTemplateAspectRepository;
