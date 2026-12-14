// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.ControlDetailAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class ControlDetailRepository(DbContext commandContext) : BaseRepository<int, ControlDetail>(commandContext), IControlDetailRepository;
