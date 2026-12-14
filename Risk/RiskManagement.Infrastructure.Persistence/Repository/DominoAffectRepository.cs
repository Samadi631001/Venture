// EPC IRepository annotates filtered rows as nullable while BaseRepository returns non-null rows.
#nullable disable
using RiskManagement.Domain.DominoAffectAgg;
using Epc.EntityFramework;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Persistence.Repository;
public class DominoAffectRepository(DbContext commandContext) : BaseRepository<int, DominoAffect>(commandContext), IDominoAffectRepository;
