// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.JobHazardFactorAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class JobHazardFactorRepository(DbContext commandContext) : BaseRepository<int, JobHazardFactor>(commandContext), IJobHazardFactorRepository;
