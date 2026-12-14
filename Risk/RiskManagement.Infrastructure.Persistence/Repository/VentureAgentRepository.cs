// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.VentureAgentAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class VentureAgentRepository(DbContext commandContext) : BaseRepository<int, VentureAgent>(commandContext), IVentureAgentRepository;
