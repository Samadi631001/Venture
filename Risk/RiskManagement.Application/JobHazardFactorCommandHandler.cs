using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardFactor;
using RiskManagement.Domain.JobHazardFactorAgg;
using RiskManagement.Domain.JobHazardFactorAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class JobHazardFactorCommandHandler(IPositionContext current, IJobHazardFactorRepository repository, IJobHazardFactorService service)
    : ICommandHandlerAsync<CreateJobHazardFactorDto, Result<Guid>>,
      ICommandHandlerAsync<EditJobHazardFactorDto, Result<bool>>,
      ICommandHandlerAsync<DeleteJobHazardFactorDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateJobHazardFactorDto command)
    {
        var item = new JobHazardFactor(current.UserGuid, current.PositionGuid)
        {
            Title = command.Title?.Trim(),
            JobHazardId = command.JobHazardId,
            Model = command.Model,
            CreationDate = command.CreationDate?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditJobHazardFactorDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new JobHazardFactor(current.UserGuid, current.PositionGuid)
        {
            Title = command.Title?.Trim(),
            JobHazardId = command.JobHazardId,
            Model = command.Model,
            CreationDate = command.CreationDate?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteJobHazardFactorDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
