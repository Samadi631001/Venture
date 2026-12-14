using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsAgent;
using RiskManagement.Domain.JobHazardsAgentAgg;
using RiskManagement.Domain.JobHazardsAgentAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class JobHazardsAgentCommandHandler(IPositionContext current, IJobHazardsAgentRepository repository, IJobHazardsAgentService service)
    : ICommandHandlerAsync<CreateJobHazardsAgentDto, Result<Guid>>,
      ICommandHandlerAsync<EditJobHazardsAgentDto, Result<bool>>,
      ICommandHandlerAsync<DeleteJobHazardsAgentDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateJobHazardsAgentDto command)
    {
        var item = new JobHazardsAgent
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            Title = command.Title?.Trim(),
            JobHazardsHdrId = command.JobHazardsHdrId,
            Model = command.Model,
            CreationDate = command.CreationDate?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditJobHazardsAgentDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new JobHazardsAgent
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            Title = command.Title?.Trim(),
            JobHazardsHdrId = command.JobHazardsHdrId,
            Model = command.Model,
            CreationDate = command.CreationDate?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Title = candidate.Title;
        item.JobHazardsHdrId = candidate.JobHazardsHdrId;
        item.Model = candidate.Model;
        item.CreationDate = candidate.CreationDate;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteJobHazardsAgentDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
