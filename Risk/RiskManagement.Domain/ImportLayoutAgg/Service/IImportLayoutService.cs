namespace RiskManagement.Domain.ImportLayoutAgg.Service;
public interface IImportLayoutService
{
    Task<bool> IsValidAsync(ImportLayout item);
}
