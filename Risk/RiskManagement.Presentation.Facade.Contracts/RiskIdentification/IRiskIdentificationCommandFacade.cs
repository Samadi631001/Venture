using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskIdentification;
namespace RiskManagement.Presentation.Facade.Contracts.RiskIdentification;
public interface IRiskIdentificationCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskIdentificationDto command);
    Task<Result<bool>> Edit(EditRiskIdentificationDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
