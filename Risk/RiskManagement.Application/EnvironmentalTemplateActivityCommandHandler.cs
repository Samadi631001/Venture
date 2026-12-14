using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateActivity;
using RiskManagement.Domain.EnvironmentalTemplateActivityAgg;
using RiskManagement.Domain.EnvironmentalTemplateActivityAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvironmentalTemplateActivityCommandHandler(IPositionContext current, IEnvironmentalTemplateActivityRepository repository, IEnvironmentalTemplateActivityService service)
    : ICommandHandlerAsync<CreateEnvironmentalTemplateActivityDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvironmentalTemplateActivityDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvironmentalTemplateActivityDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvironmentalTemplateActivityDto command)
    {
        var item = new EnvironmentalTemplateActivity(current.UserGuid, current.PositionGuid)
        {
            EnvironmentalActivityId = command.EnvironmentalActivityId,
            EnvironmentalTemplateUnitId = command.EnvironmentalTemplateUnitId,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvironmentalTemplateActivityDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvironmentalTemplateActivity(current.UserGuid, current.PositionGuid)
        {
            EnvironmentalActivityId = command.EnvironmentalActivityId,
            EnvironmentalTemplateUnitId = command.EnvironmentalTemplateUnitId,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvironmentalTemplateActivityDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
