namespace RiskManagement.Domain.TblConvertRiskAgg.Service;
public interface ITblConvertRiskService
{
    Task<bool> IsValidAsync(TblConvertRisk item);
}
