using Epc.Company.Query;
using RiskManagement.Application.Contracts.HdrStructure;
namespace RiskManagement.Presentation.Facade.Contracts.HdrStructure;
public interface IHdrStructureCommandFacade
{
    Task<Result<Guid>> Create(CreateHdrStructureDto command);
    Task<Result<bool>> Edit(EditHdrStructureDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
