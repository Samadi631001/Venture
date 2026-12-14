// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.DominoEffectAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class DominoEffectRepository(DbContext commandContext) : BaseRepository<int, DominoEffect>(commandContext), IDominoEffectRepository;
