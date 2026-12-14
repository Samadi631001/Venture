using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskIdentification;
namespace RiskManagement.Presentation.Facade.Contracts.RiskIdentification;
public interface IRiskIdentificationQueryFacade
{
    Task<Result<List<RiskIdentificationListDto>>> List();
    Task<Result<RiskIdentificationDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskIdentificationComboDto>>> GetForCombo();
}
