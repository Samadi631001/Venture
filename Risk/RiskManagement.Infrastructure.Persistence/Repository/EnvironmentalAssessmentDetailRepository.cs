// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class EnvironmentalAssessmentDetailRepository(DbContext commandContext) : BaseRepository<int, EnvironmentalAssessmentDetail>(commandContext), IEnvironmentalAssessmentDetailRepository;
