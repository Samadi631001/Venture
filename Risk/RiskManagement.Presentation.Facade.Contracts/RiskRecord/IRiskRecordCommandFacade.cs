using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskRecord;
namespace RiskManagement.Presentation.Facade.Contracts.RiskRecord;
public interface IRiskRecordCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskRecordDto command);
    Task<Result<bool>> Edit(EditRiskRecordDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
