// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.VenturePositiveFactorAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class VenturePositiveFactorRepository(DbContext commandContext) : BaseRepository<int, VenturePositiveFactor>(commandContext), IVenturePositiveFactorRepository;
