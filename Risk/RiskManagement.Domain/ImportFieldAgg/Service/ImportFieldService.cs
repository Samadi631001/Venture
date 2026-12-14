using RiskManagement.Domain.ImportLayoutAgg;
namespace RiskManagement.Domain.ImportFieldAgg.Service;

public class ImportFieldService(IImportLayoutRepository importLayoutRepository) : IImportFieldService
{
    public async Task<bool> IsValidAsync(ImportField item)
    {
        if (item.LName?.Length > 20) return false;
        if (item.FName?.Length > 50) return false;
        if (item.ImportLayoutId == null && item.RowNumber == null && string.IsNullOrWhiteSpace(item.LName) && string.IsNullOrWhiteSpace(item.FName) && item.FieldType == null && item.ColumnNumber == null && item.CharacterCount == null && item.StartIndex == null) return false;
        if (item.ImportLayoutId != null && !await importLayoutRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ImportLayoutId)) return false;
        return true;
    }
}
