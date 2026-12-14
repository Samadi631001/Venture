using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.FormDefinition;
namespace RiskManagement.Presentation.Facade.Contracts.FormDefinition;
public interface IFormDefinitionQueryFacade
{
    Task<Result<List<FormDefinitionListDto>>> List();
    Task<Result<FormDefinitionDetailDto>> GetDetails(Guid guid);
    Task<Result<List<FormDefinitionComboDto>>> GetForCombo();
}
