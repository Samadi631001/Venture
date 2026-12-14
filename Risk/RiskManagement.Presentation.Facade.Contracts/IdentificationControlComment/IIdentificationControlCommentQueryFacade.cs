using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentificationControlComment;
namespace RiskManagement.Presentation.Facade.Contracts.IdentificationControlComment;
public interface IIdentificationControlCommentQueryFacade
{
    Task<Result<List<IdentificationControlCommentListDto>>> List();
    Task<Result<IdentificationControlCommentDetailDto>> GetDetails(Guid guid);
    Task<Result<List<IdentificationControlCommentComboDto>>> GetForCombo();
}
