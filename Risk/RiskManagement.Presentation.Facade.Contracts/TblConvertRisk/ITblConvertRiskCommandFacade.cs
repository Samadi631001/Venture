using Epc.Company.Query;
using RiskManagement.Application.Contracts.TblConvertRisk;
namespace RiskManagement.Presentation.Facade.Contracts.TblConvertRisk;
public interface ITblConvertRiskCommandFacade
{
    Task<Result<Guid>> Create(CreateTblConvertRiskDto command);
    Task<Result<bool>> Edit(EditTblConvertRiskDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
