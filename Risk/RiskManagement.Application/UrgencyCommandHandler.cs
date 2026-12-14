using Epc.Company.Query;
using RiskManagement.Application.Contracts.Urgency;
using RiskManagement.Domain.UrgencyAgg;
using RiskManagement.Domain.UrgencyAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class UrgencyCommandHandler(IPositionContext current, IUrgencyRepository repository, IUrgencyService service)
    : ICommandHandlerAsync<CreateUrgencyDto, Result<Guid>>,
      ICommandHandlerAsync<EditUrgencyDto, Result<bool>>,
      ICommandHandlerAsync<DeleteUrgencyDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateUrgencyDto command)
    {
        var item = new Urgency(current.UserGuid, current.PositionGuid)
        {
            UrgencyDescription = command.UrgencyDescription?.Trim(),
            UrgencyNumber = command.UrgencyNumber,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditUrgencyDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new Urgency(current.UserGuid, current.PositionGuid)
        {
            UrgencyDescription = command.UrgencyDescription?.Trim(),
            UrgencyNumber = command.UrgencyNumber,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteUrgencyDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
