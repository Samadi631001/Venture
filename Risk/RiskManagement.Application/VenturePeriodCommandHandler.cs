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
        var item = new VenturePeriod
        {
            PositionGuid = current.PositionGuid,
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            ClosePeriod = command.ClosePeriod,
            PeriodDesc = command.PeriodDesc?.Trim(),
            IsDisplay = command.IsDisplay,
            Fkey = command.Fkey
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVenturePeriodDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VenturePeriod
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            ClosePeriod = command.ClosePeriod,
            PeriodDesc = command.PeriodDesc?.Trim(),
            IsDisplay = command.IsDisplay,
            Fkey = command.Fkey
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.StartDate = candidate.StartDate;
        item.EndDate = candidate.EndDate;
        item.ClosePeriod = candidate.ClosePeriod;
        item.PeriodDesc = candidate.PeriodDesc;
        item.IsDisplay = candidate.IsDisplay;
        item.Fkey = candidate.Fkey;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVenturePeriodDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
