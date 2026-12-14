using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazard;
using RiskManagement.Domain.JobHazardAgg;
using RiskManagement.Domain.JobHazardAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class JobHazardCommandHandler(IPositionContext current, IJobHazardRepository repository, IJobHazardService service)
    : ICommandHandlerAsync<CreateJobHazardDto, Result<Guid>>,
      ICommandHandlerAsync<EditJobHazardDto, Result<bool>>,
      ICommandHandlerAsync<DeleteJobHazardDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateJobHazardDto command)
    {
        var item = new JobHazard(current.UserGuid, current.PositionGuid)
        {
            CreationDate = command.CreationDate?.Trim(),
            Title = command.Title?.Trim(),
            HazardTypeId = command.HazardTypeId,
            FormNumber = command.FormNumber,
            FormDate = command.FormDate?.Trim(),
            ProcessPeriodId = command.ProcessPeriodId,
            ProcessStepId = command.ProcessStepId,
            NormalType = command.NormalType,
            SendType = command.SendType,
            JobHazardPeriodId = command.JobHazardPeriodId,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditJobHazardDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new JobHazard(current.UserGuid, current.PositionGuid)
        {
            CreationDate = command.CreationDate?.Trim(),
            Title = command.Title?.Trim(),
            HazardTypeId = command.HazardTypeId,
            FormNumber = command.FormNumber,
            FormDate = command.FormDate?.Trim(),
            ProcessPeriodId = command.ProcessPeriodId,
            ProcessStepId = command.ProcessStepId,
            NormalType = command.NormalType,
            SendType = command.SendType,
            JobHazardPeriodId = command.JobHazardPeriodId,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteJobHazardDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
