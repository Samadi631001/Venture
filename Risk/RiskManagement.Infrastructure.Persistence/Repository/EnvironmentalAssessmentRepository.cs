// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvironmentalAssessmentAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvironmentalAssessmentRepository(DbContext commandContext) : BaseRepository<int, EnvironmentalAssessment>(commandContext), IEnvironmentalAssessmentRepository;
