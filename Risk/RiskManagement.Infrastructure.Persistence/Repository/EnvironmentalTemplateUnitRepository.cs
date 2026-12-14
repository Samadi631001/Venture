// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvironmentalTemplateUnitAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvironmentalTemplateUnitRepository(DbContext commandContext) : BaseRepository<int, EnvironmentalTemplateUnit>(commandContext), IEnvironmentalTemplateUnitRepository;
