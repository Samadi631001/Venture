namespace RiskManagement.Domain.ImportFieldAgg.Service;
public interface IImportFieldService
{
    Task<bool> IsValidAsync(ImportField item);
}
