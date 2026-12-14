using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.FormDefinition;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.FormDefinition;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class FormDefinitionQueryFacade(IQueryBusAsync queryBusAsync) : IFormDefinitionQueryFacade
{
    [RequirePermission(Permissions.FormDefinitionRead)]
    public Task<Result<List<FormDefinitionListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<FormDefinitionListDto>>>();

    [RequirePermission(Permissions.FormDefinitionRead)]
    public Task<Result<FormDefinitionDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<FormDefinitionDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.FormDefinitionRead)]
    public Task<Result<List<FormDefinitionComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<FormDefinitionComboDto>>>();

}
