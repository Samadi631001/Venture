// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.ProcessDorehHdrAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class ProcessDorehHdrRepository(DbContext commandContext) : BaseRepository<int, ProcessDorehHdr>(commandContext), IProcessDorehHdrRepository;
