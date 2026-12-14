// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.JobHazardsHeaderAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class JobHazardsHeaderRepository(DbContext commandContext) : BaseRepository<int, JobHazardsHeader>(commandContext), IJobHazardsHeaderRepository;
