// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvTemplateActivityAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvTemplateActivityRepository(DbContext commandContext) : BaseRepository<int, EnvTemplateActivity>(commandContext), IEnvTemplateActivityRepository;
