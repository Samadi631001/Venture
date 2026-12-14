// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvironmentalTemplateActivityAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvironmentalTemplateActivityRepository(DbContext commandContext) : BaseRepository<int, EnvironmentalTemplateActivity>(commandContext), IEnvironmentalTemplateActivityRepository;
