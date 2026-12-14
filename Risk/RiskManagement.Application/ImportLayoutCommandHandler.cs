using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImportLayout;
using RiskManagement.Domain.ImportLayoutAgg;
using RiskManagement.Domain.ImportLayoutAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ImportLayoutCommandHandler(IPositionContext current, IImportLayoutRepository repository, IImportLayoutService service)
    : ICommandHandlerAsync<CreateImportLayoutDto, Result<Guid>>,
      ICommandHandlerAsync<EditImportLayoutDto, Result<bool>>,
      ICommandHandlerAsync<DeleteImportLayoutDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateImportLayoutDto command)
    {
        var item = new ImportLayout(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            Separator = command.Separator?.Trim(),
            FileType = command.FileType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditImportLayoutDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new ImportLayout(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            Separator = command.Separator?.Trim(),
            FileType = command.FileType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteImportLayoutDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
