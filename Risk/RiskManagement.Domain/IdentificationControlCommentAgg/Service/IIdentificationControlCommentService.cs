namespace RiskManagement.Domain.IdentificationControlCommentAgg.Service;
public interface IIdentificationControlCommentService
{
    Task<bool> IsValidAsync(IdentificationControlComment item);
}
