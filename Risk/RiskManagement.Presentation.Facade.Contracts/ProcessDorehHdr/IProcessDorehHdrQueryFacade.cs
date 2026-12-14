using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ProcessDorehHdr;
namespace RiskManagement.Presentation.Facade.Contracts.ProcessDorehHdr;
public interface IProcessDorehHdrQueryFacade
{
    Task<Result<List<ProcessDorehHdrListDto>>> List();
    Task<Result<ProcessDorehHdrDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ProcessDorehHdrComboDto>>> GetForCombo();
}
