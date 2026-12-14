using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsAnalysis;
using RiskManagement.Domain.JobHazardsAnalysisAgg;
using RiskManagement.Domain.JobHazardsAnalysisAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class JobHazardsAnalysisCommandHandler(IPositionContext current, IJobHazardsAnalysisRepository repository, IJobHazardsAnalysisService service)
    : ICommandHandlerAsync<CreateJobHazardsAnalysisDto, Result<Guid>>,
      ICommandHandlerAsync<EditJobHazardsAnalysisDto, Result<bool>>,
      ICommandHandlerAsync<DeleteJobHazardsAnalysisDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateJobHazardsAnalysisDto command)
    {
        var item = new JobHazardsAnalysis
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            JobHazardsHdrId = command.JobHazardsHdrId,
            TblProbabilityId = command.TblProbabilityId,
            IntensityId = command.IntensityId,
            CreationDate = command.CreationDate?.Trim(),
            JobHazardsPeriodId = command.JobHazardsPeriodId,
            TypeSend = command.TypeSend
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditJobHazardsAnalysisDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new JobHazardsAnalysis
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            JobHazardsHdrId = command.JobHazardsHdrId,
            TblProbabilityId = command.TblProbabilityId,
            IntensityId = command.IntensityId,
            CreationDate = command.CreationDate?.Trim(),
            JobHazardsPeriodId = command.JobHazardsPeriodId,
            TypeSend = command.TypeSend
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.JobHazardsHdrId = candidate.JobHazardsHdrId;
        item.TblProbabilityId = candidate.TblProbabilityId;
        item.IntensityId = candidate.IntensityId;
        item.CreationDate = candidate.CreationDate;
        item.JobHazardsPeriodId = candidate.JobHazardsPeriodId;
        item.TypeSend = candidate.TypeSend;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteJobHazardsAnalysisDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
