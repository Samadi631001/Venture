// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.FormDefinitionAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class FormDefinitionRepository(DbContext commandContext) : BaseRepository<int, FormDefinition>(commandContext), IFormDefinitionRepository;
