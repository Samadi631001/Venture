using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentificationControlComment;
namespace RiskManagement.Presentation.Facade.Contracts.IdentificationControlComment;
public interface IIdentificationControlCommentCommandFacade
{
    Task<Result<Guid>> Create(CreateIdentificationControlCommentDto command);
    Task<Result<bool>> Edit(EditIdentificationControlCommentDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
