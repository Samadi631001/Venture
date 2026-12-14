using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.FlwProcessBox;
namespace RiskManagement.Presentation.Facade.Contracts.FlwProcessBox;
public interface IFlwProcessBoxQueryFacade
{
    Task<Result<List<FlwProcessBoxListDto>>> List();
    Task<Result<FlwProcessBoxDetailDto>> GetDetails(Guid guid);
    Task<Result<List<FlwProcessBoxComboDto>>> GetForCombo();
}
