using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskMitigationAction;
using RiskManagement.Domain.RiskMitigationActionAgg;
using RiskManagement.Domain.RiskMitigationActionAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskMitigationActionCommandHandler(IPositionContext current, IRiskMitigationActionRepository repository, IRiskMitigationActionService service)
    : ICommandHandlerAsync<CreateRiskMitigationActionDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskMitigationActionDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskMitigationActionDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskMitigationActionDto command)
    {
        var item = new RiskMitigationAction(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            RiskDetailId = command.RiskDetailId,
            State = command.State
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskMitigationActionDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskMitigationAction(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            RiskDetailId = command.RiskDetailId,
            State = command.State
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskMitigationActionDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
