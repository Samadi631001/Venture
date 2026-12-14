// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.ProcessStepAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class ProcessStepRepository(DbContext commandContext) : BaseRepository<int, ProcessStep>(commandContext), IProcessStepRepository;
