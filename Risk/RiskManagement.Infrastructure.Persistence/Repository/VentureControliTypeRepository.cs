// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.VentureControliTypeAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class VentureControliTypeRepository(DbContext commandContext) : BaseRepository<int, VentureControliType>(commandContext), IVentureControliTypeRepository;
