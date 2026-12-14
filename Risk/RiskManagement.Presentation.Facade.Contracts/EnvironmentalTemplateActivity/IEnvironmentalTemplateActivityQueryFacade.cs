using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateActivity;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateActivity;
public interface IEnvironmentalTemplateActivityQueryFacade
{
    Task<Result<List<EnvironmentalTemplateActivityListDto>>> List();
    Task<Result<EnvironmentalTemplateActivityDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvironmentalTemplateActivityComboDto>>> GetForCombo();
}
