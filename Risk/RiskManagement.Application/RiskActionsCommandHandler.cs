using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskActions;
using RiskManagement.Domain.RiskActionsAgg;
using RiskManagement.Domain.RiskActionsAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskActionsCommandHandler(IPositionContext current, IRiskActionsRepository repository, IRiskActionsService service)
    : ICommandHandlerAsync<CreateRiskActionsDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskActionsDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskActionsDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskActionsDto command)
    {
        var item = new RiskActions
        {
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            RiskDtlFkey = command.RiskDtlFkey,
            State = command.State
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskActionsDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskActions
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            RiskDtlFkey = command.RiskDtlFkey,
            State = command.State
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Desc = candidate.Desc;
        item.RiskDtlFkey = candidate.RiskDtlFkey;
        item.State = candidate.State;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskActionsDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
