using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateUnit;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateUnit;
public interface IEnvironmentalTemplateUnitCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvironmentalTemplateUnitDto command);
    Task<Result<bool>> Edit(EditEnvironmentalTemplateUnitDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
