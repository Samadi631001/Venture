// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.HazardTypeAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class HazardTypeRepository(DbContext commandContext) : BaseRepository<int, HazardType>(commandContext), IHazardTypeRepository;
