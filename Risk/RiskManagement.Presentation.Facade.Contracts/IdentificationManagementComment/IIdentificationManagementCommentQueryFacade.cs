using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentificationManagementComment;
namespace RiskManagement.Presentation.Facade.Contracts.IdentificationManagementComment;
public interface IIdentificationManagementCommentQueryFacade
{
    Task<Result<List<IdentificationManagementCommentListDto>>> List();
    Task<Result<IdentificationManagementCommentDetailDto>> GetDetails(Guid guid);
    Task<Result<List<IdentificationManagementCommentComboDto>>> GetForCombo();
}
