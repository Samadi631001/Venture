using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsPeriod;
using RiskManagement.Domain.JobHazardsPeriodAgg;
using RiskManagement.Domain.JobHazardsPeriodAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class JobHazardsPeriodCommandHandler(IPositionContext current, IJobHazardsPeriodRepository repository, IJobHazardsPeriodService service)
    : ICommandHandlerAsync<CreateJobHazardsPeriodDto, Result<Guid>>,
      ICommandHandlerAsync<EditJobHazardsPeriodDto, Result<bool>>,
      ICommandHandlerAsync<DeleteJobHazardsPeriodDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateJobHazardsPeriodDto command)
    {
        var item = new JobHazardsPeriod
        {
            PositionGuid = current.PositionGuid,
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            ClosePeriod = command.ClosePeriod,
            PeriodDesc = command.PeriodDesc?.Trim(),
            IsDisplay = command.IsDisplay,
            JobHazardsPeriodId = command.JobHazardsPeriodId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditJobHazardsPeriodDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new JobHazardsPeriod
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            ClosePeriod = command.ClosePeriod,
            PeriodDesc = command.PeriodDesc?.Trim(),
            IsDisplay = command.IsDisplay,
            JobHazardsPeriodId = command.JobHazardsPeriodId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.StartDate = candidate.StartDate;
        item.EndDate = candidate.EndDate;
        item.ClosePeriod = candidate.ClosePeriod;
        item.PeriodDesc = candidate.PeriodDesc;
        item.IsDisplay = candidate.IsDisplay;
        item.JobHazardsPeriodId = candidate.JobHazardsPeriodId;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteJobHazardsPeriodDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
