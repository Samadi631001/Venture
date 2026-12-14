using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePeriod;
using RiskManagement.Domain.VenturePeriodAgg;
using RiskManagement.Domain.VenturePeriodAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VenturePeriodCommandHandler(IPositionContext current, IVenturePeriodRepository repository, IVenturePeriodService service)
    : ICommandHandlerAsync<CreateVenturePeriodDto, Result<Guid>>,
      ICommandHandlerAsync<EditVenturePeriodDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVenturePeriodDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVenturePeriodDto command)
    {
        var item = new VenturePeriod(current.UserGuid, current.PositionGuid)
        {
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            ClosePeriod = command.ClosePeriod,
            PeriodDescription = command.PeriodDescription?.Trim(),
            IsVisible = command.IsVisible,
            RelatedId = command.RelatedId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVenturePeriodDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VenturePeriod(current.UserGuid, current.PositionGuid)
        {
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            ClosePeriod = command.ClosePeriod,
            PeriodDescription = command.PeriodDescription?.Trim(),
            IsVisible = command.IsVisible,
            RelatedId = command.RelatedId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVenturePeriodDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
