using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskType;
using RiskManagement.Domain.RiskTypeAgg;
using RiskManagement.Domain.RiskTypeAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskTypeCommandHandler(IPositionContext current, IRiskTypeRepository repository, IRiskTypeService service, IUserManagement directory)
    : ICommandHandlerAsync<CreateRiskTypeDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskTypeDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskTypeDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskTypeDto command)
    {
        if (string.IsNullOrWhiteSpace(command.Title) || command.Title.Length > 300)
            return Result<Guid>.Failure(Guid.Empty, "مقادیر وارد شده معتبر نیستند.");
        if (command.UnitGuid == Guid.Empty || !(await directory.Units(default)).Any(u => u.Guid == command.UnitGuid))
            return Result<Guid>.Failure(Guid.Empty, "اداره معتبر نیست.");
        if (await service.IsDuplicate(command.Title, 0))
            return Result<Guid>.Failure(Guid.Empty, "مقدار تکراری است.");
        var item = new RiskType(current.UserGuid, current.PositionGuid, command.Title, command.UnitGuid);
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskTypeDto command)
    {
        if (string.IsNullOrWhiteSpace(command.Title) || command.Title.Length > 300)
            return Result<bool>.Failure(false, "مقادیر وارد شده معتبر نیستند.");
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        if (command.UnitGuid == Guid.Empty || !(await directory.Units(default)).Any(u => u.Guid == command.UnitGuid))
            return Result<bool>.Failure(false, "اداره معتبر نیست.");
        if (await service.IsDuplicate(command.Title, item.Id))
            return Result<bool>.Failure(false, "مقدار تکراری است.");
        item.Edit(current.UserGuid, command.Title, command.UnitGuid);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskTypeDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        if (service.HasHistory(item)) return Result<bool>.Failure(false, "به دلیل وجود سابقه امکان حذف وجود ندارد.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
