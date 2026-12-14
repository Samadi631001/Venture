// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.IdentificationManagementCommentAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class IdentificationManagementCommentRepository(DbContext commandContext) : BaseRepository<int, IdentificationManagementComment>(commandContext), IIdentificationManagementCommentRepository;
