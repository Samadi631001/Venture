using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ControlDetail;
namespace RiskManagement.Presentation.Facade.Contracts.ControlDetail;
public interface IControlDetailQueryFacade
{
    Task<Result<List<ControlDetailListDto>>> List();
    Task<Result<ControlDetailDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ControlDetailComboDto>>> GetForCombo();
}
