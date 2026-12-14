// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.IdentificationControlCommentAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class IdentificationControlCommentRepository(DbContext commandContext) : BaseRepository<int, IdentificationControlComment>(commandContext), IIdentificationControlCommentRepository;
