// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.JobHazardsAgentAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class JobHazardsAgentRepository(DbContext commandContext) : BaseRepository<int, JobHazardsAgent>(commandContext), IJobHazardsAgentRepository;
