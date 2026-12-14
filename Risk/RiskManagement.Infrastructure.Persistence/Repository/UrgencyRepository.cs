// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.UrgencyAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class UrgencyRepository(DbContext commandContext) : BaseRepository<int, Urgency>(commandContext), IUrgencyRepository;
