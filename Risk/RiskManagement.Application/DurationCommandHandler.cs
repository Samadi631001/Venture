using Epc.Company.Query;
using RiskManagement.Application.Contracts.Duration;
using RiskManagement.Domain.DurationAgg;
using RiskManagement.Domain.DurationAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class DurationCommandHandler(IPositionContext current, IDurationRepository repository, IDurationService service)
    : ICommandHandlerAsync<CreateDurationDto, Result<Guid>>,
      ICommandHandlerAsync<EditDurationDto, Result<bool>>,
      ICommandHandlerAsync<DeleteDurationDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateDurationDto command)
    {
        var item = new Duration(current.UserGuid, current.PositionGuid)
        {
            DurationDescription = command.DurationDescription?.Trim(),
            DurationNumber = command.DurationNumber,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditDurationDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new Duration(current.UserGuid, current.PositionGuid)
        {
            DurationDescription = command.DurationDescription?.Trim(),
            DurationNumber = command.DurationNumber,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteDurationDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
