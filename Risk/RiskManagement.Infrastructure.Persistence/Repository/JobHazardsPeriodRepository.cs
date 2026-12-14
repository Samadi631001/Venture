// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.JobHazardsPeriodAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class JobHazardsPeriodRepository(DbContext commandContext) : BaseRepository<int, JobHazardsPeriod>(commandContext), IJobHazardsPeriodRepository;
