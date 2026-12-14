using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskConversion;
namespace RiskManagement.Presentation.Facade.Contracts.RiskConversion;
public interface IRiskConversionCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskConversionDto command);
    Task<Result<bool>> Edit(EditRiskConversionDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
