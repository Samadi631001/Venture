// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.JobHazardPeriodAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class JobHazardPeriodRepository(DbContext commandContext) : BaseRepository<int, JobHazardPeriod>(commandContext), IJobHazardPeriodRepository;
