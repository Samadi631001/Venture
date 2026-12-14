// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.ImediacyAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class ImediacyRepository(DbContext commandContext) : BaseRepository<int, Imediacy>(commandContext), IImediacyRepository;
