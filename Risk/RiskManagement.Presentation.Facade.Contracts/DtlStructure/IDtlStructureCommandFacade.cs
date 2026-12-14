using Epc.Company.Query;
using RiskManagement.Application.Contracts.DtlStructure;
namespace RiskManagement.Presentation.Facade.Contracts.DtlStructure;
public interface IDtlStructureCommandFacade
{
    Task<Result<Guid>> Create(CreateDtlStructureDto command);
    Task<Result<bool>> Edit(EditDtlStructureDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
