using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateAspect;
using RiskManagement.Domain.EnvironmentalTemplateAspectAgg;
using RiskManagement.Domain.EnvironmentalTemplateAspectAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvironmentalTemplateAspectCommandHandler(IPositionContext current, IEnvironmentalTemplateAspectRepository repository, IEnvironmentalTemplateAspectService service)
    : ICommandHandlerAsync<CreateEnvironmentalTemplateAspectDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvironmentalTemplateAspectDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvironmentalTemplateAspectDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvironmentalTemplateAspectDto command)
    {
        var item = new EnvironmentalTemplateAspect(current.UserGuid, current.PositionGuid)
        {
            TableId = command.TableId,
            EnvironmentalTemplateActivityId = command.EnvironmentalTemplateActivityId,
            ProcessType = command.ProcessType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvironmentalTemplateAspectDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvironmentalTemplateAspect(current.UserGuid, current.PositionGuid)
        {
            TableId = command.TableId,
            EnvironmentalTemplateActivityId = command.EnvironmentalTemplateActivityId,
            ProcessType = command.ProcessType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvironmentalTemplateAspectDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
