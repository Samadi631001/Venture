// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.RiskIdentificationAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class RiskIdentificationRepository(DbContext commandContext) : BaseRepository<int, RiskIdentification>(commandContext), IRiskIdentificationRepository;
