using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardPeriod;
using RiskManagement.Domain.JobHazardPeriodAgg;
using RiskManagement.Domain.JobHazardPeriodAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class JobHazardPeriodCommandHandler(IPositionContext current, IJobHazardPeriodRepository repository, IJobHazardPeriodService service)
    : ICommandHandlerAsync<CreateJobHazardPeriodDto, Result<Guid>>,
      ICommandHandlerAsync<EditJobHazardPeriodDto, Result<bool>>,
      ICommandHandlerAsync<DeleteJobHazardPeriodDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateJobHazardPeriodDto command)
    {
        var item = new JobHazardPeriod(current.UserGuid, current.PositionGuid)
        {
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            ClosePeriod = command.ClosePeriod,
            PeriodDescription = command.PeriodDescription?.Trim(),
            IsVisible = command.IsVisible,
            JobHazardPeriodId = command.JobHazardPeriodId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditJobHazardPeriodDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new JobHazardPeriod(current.UserGuid, current.PositionGuid)
        {
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            ClosePeriod = command.ClosePeriod,
            PeriodDescription = command.PeriodDescription?.Trim(),
            IsVisible = command.IsVisible,
            JobHazardPeriodId = command.JobHazardPeriodId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteJobHazardPeriodDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
