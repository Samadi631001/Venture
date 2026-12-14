using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentificationManagementComment;
namespace RiskManagement.Presentation.Facade.Contracts.IdentificationManagementComment;
public interface IIdentificationManagementCommentCommandFacade
{
    Task<Result<Guid>> Create(CreateIdentificationManagementCommentDto command);
    Task<Result<bool>> Edit(EditIdentificationManagementCommentDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
