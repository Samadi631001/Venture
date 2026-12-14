// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.JobHazardsAnalysisAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class JobHazardsAnalysisRepository(DbContext commandContext) : BaseRepository<int, JobHazardsAnalysis>(commandContext), IJobHazardsAnalysisRepository;
