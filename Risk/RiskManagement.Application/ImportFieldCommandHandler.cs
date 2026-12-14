using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImportField;
using RiskManagement.Domain.ImportFieldAgg;
using RiskManagement.Domain.ImportFieldAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ImportFieldCommandHandler(IPositionContext current, IImportFieldRepository repository, IImportFieldService service)
    : ICommandHandlerAsync<CreateImportFieldDto, Result<Guid>>,
      ICommandHandlerAsync<EditImportFieldDto, Result<bool>>,
      ICommandHandlerAsync<DeleteImportFieldDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateImportFieldDto command)
    {
        var item = new ImportField(current.UserGuid, current.PositionGuid)
        {
            ImportLayoutId = command.ImportLayoutId,
            RowNumber = command.RowNumber,
            LName = command.LName?.Trim(),
            FName = command.FName?.Trim(),
            FieldType = command.FieldType,
            ColumnNumber = command.ColumnNumber,
            CharacterCount = command.CharacterCount,
            StartIndex = command.StartIndex
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditImportFieldDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new ImportField(current.UserGuid, current.PositionGuid)
        {
            ImportLayoutId = command.ImportLayoutId,
            RowNumber = command.RowNumber,
            LName = command.LName?.Trim(),
            FName = command.FName?.Trim(),
            FieldType = command.FieldType,
            ColumnNumber = command.ColumnNumber,
            CharacterCount = command.CharacterCount,
            StartIndex = command.StartIndex
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteImportFieldDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
