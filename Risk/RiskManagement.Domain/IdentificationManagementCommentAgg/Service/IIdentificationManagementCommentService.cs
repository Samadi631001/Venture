namespace RiskManagement.Domain.IdentificationManagementCommentAgg.Service;
public interface IIdentificationManagementCommentService
{
    Task<bool> IsValidAsync(IdentificationManagementComment item);
}
