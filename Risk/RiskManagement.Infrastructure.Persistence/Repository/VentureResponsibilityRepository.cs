// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.VentureResponsibilityAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class VentureResponsibilityRepository(DbContext commandContext) : BaseRepository<int, VentureResponsibility>(commandContext), IVentureResponsibilityRepository;
