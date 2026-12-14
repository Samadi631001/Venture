// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.VentureAnalysisAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class VentureAnalysisRepository(DbContext commandContext) : BaseRepository<int, VentureAnalysis>(commandContext), IVentureAnalysisRepository;
