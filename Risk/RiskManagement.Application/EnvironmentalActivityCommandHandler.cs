using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalActivity;
using RiskManagement.Domain.EnvironmentalActivityAgg;
using RiskManagement.Domain.EnvironmentalActivityAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvironmentalActivityCommandHandler(IPositionContext current, IEnvironmentalActivityRepository repository, IEnvironmentalActivityService service)
    : ICommandHandlerAsync<CreateEnvironmentalActivityDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvironmentalActivityDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvironmentalActivityDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvironmentalActivityDto command)
    {
        var item = new EnvironmentalActivity(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            Exception = command.Exception,
            ProcessType = command.ProcessType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvironmentalActivityDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvironmentalActivity(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            Exception = command.Exception,
            ProcessType = command.ProcessType
        };
        if (!await service.IsValidAsync(candidate, item.Id)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvironmentalActivityDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
