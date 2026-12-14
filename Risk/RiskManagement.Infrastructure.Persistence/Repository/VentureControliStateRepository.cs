// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.VentureControliStateAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class VentureControliStateRepository(DbContext commandContext) : BaseRepository<int, VentureControliState>(commandContext), IVentureControliStateRepository;
