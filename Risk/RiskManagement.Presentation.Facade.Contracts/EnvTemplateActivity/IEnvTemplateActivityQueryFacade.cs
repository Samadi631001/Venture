using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvTemplateActivity;
namespace RiskManagement.Presentation.Facade.Contracts.EnvTemplateActivity;
public interface IEnvTemplateActivityQueryFacade
{
    Task<Result<List<EnvTemplateActivityListDto>>> List();
    Task<Result<EnvTemplateActivityDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvTemplateActivityComboDto>>> GetForCombo();
}
