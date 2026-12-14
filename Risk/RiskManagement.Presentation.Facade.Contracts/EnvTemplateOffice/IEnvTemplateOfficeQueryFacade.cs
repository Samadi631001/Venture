using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvTemplateOffice;
namespace RiskManagement.Presentation.Facade.Contracts.EnvTemplateOffice;
public interface IEnvTemplateOfficeQueryFacade
{
    Task<Result<List<EnvTemplateOfficeListDto>>> List();
    Task<Result<EnvTemplateOfficeDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvTemplateOfficeComboDto>>> GetForCombo();
}
