using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateAspect;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateAspect;
public interface IEnvironmentalTemplateAspectQueryFacade
{
    Task<Result<List<EnvironmentalTemplateAspectListDto>>> List();
    Task<Result<EnvironmentalTemplateAspectDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvironmentalTemplateAspectComboDto>>> GetForCombo();
}
