// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.VentureControlTypeAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class VentureControlTypeRepository(DbContext commandContext) : BaseRepository<int, VentureControlType>(commandContext), IVentureControlTypeRepository;
