using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardAnalysis;
using RiskManagement.Domain.JobHazardAnalysisAgg;
using RiskManagement.Domain.JobHazardAnalysisAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class JobHazardAnalysisCommandHandler(IPositionContext current, IJobHazardAnalysisRepository repository, IJobHazardAnalysisService service)
    : ICommandHandlerAsync<CreateJobHazardAnalysisDto, Result<Guid>>,
      ICommandHandlerAsync<EditJobHazardAnalysisDto, Result<bool>>,
      ICommandHandlerAsync<DeleteJobHazardAnalysisDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateJobHazardAnalysisDto command)
    {
        var item = new JobHazardAnalysis(current.UserGuid, current.PositionGuid)
        {
            JobHazardId = command.JobHazardId,
            VentureProbabilityId = command.VentureProbabilityId,
            IntensityId = command.IntensityId,
            CreationDate = command.CreationDate?.Trim(),
            JobHazardPeriodId = command.JobHazardPeriodId,
            SendType = command.SendType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditJobHazardAnalysisDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new JobHazardAnalysis(current.UserGuid, current.PositionGuid)
        {
            JobHazardId = command.JobHazardId,
            VentureProbabilityId = command.VentureProbabilityId,
            IntensityId = command.IntensityId,
            CreationDate = command.CreationDate?.Trim(),
            JobHazardPeriodId = command.JobHazardPeriodId,
            SendType = command.SendType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteJobHazardAnalysisDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
