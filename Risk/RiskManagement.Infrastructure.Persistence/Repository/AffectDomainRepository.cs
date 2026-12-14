// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.AffectDomainAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class AffectDomainRepository(DbContext commandContext) : BaseRepository<int, AffectDomain>(commandContext), IAffectDomainRepository;
