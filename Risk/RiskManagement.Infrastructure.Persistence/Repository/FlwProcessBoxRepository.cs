// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.FlwProcessBoxAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class FlwProcessBoxRepository(DbContext commandContext) : BaseRepository<int, FlwProcessBox>(commandContext), IFlwProcessBoxRepository;
