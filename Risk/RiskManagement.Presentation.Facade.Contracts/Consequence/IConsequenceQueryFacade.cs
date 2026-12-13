using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Consequence;
namespace RiskManagement.Presentation.Facade.Contracts.Consequence;
public interface IConsequenceQueryFacade
{
    Task<Result<List<ConsequenceListDto>>> List();
    Task<Result<ConsequenceDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ConsequenceComboDto>>> GetForCombo();
}
