using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ControlHeader;
namespace RiskManagement.Presentation.Facade.Contracts.ControlHeader;
public interface IControlHeaderQueryFacade
{
    Task<Result<List<ControlHeaderListDto>>> List();
    Task<Result<ControlHeaderDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ControlHeaderComboDto>>> GetForCombo();
}
