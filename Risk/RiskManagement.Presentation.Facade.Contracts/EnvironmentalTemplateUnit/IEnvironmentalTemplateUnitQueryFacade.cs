using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateUnit;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateUnit;
public interface IEnvironmentalTemplateUnitQueryFacade
{
    Task<Result<List<EnvironmentalTemplateUnitListDto>>> List();
    Task<Result<EnvironmentalTemplateUnitDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvironmentalTemplateUnitComboDto>>> GetForCombo();
}
