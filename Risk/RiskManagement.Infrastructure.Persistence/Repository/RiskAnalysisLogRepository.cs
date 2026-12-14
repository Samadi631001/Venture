// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.RiskAnalysisLogAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class RiskAnalysisLogRepository(DbContext commandContext) : BaseRepository<int, RiskAnalysisLog>(commandContext), IRiskAnalysisLogRepository;
