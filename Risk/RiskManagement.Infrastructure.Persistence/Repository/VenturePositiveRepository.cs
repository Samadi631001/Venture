// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.VenturePositiveAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class VenturePositiveRepository(DbContext commandContext) : BaseRepository<int, VenturePositive>(commandContext), IVenturePositiveRepository;
