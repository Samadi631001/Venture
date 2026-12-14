// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.VentureColumnNameAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class VentureColumnNameRepository(DbContext commandContext) : BaseRepository<int, VentureColumnName>(commandContext), IVentureColumnNameRepository;
