// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.RiskAnalysisAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class RiskAnalysisRepository(DbContext commandContext) : BaseRepository<int, RiskAnalysis>(commandContext), IRiskAnalysisRepository;
