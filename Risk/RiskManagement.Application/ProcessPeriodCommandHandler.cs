using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessPeriod;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.ProcessPeriodAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ProcessPeriodCommandHandler(IPositionContext current, IProcessPeriodRepository repository, IProcessPeriodService service)
    : ICommandHandlerAsync<CreateProcessPeriodDto, Result<Guid>>,
      ICommandHandlerAsync<EditProcessPeriodDto, Result<bool>>,
      ICommandHandlerAsync<DeleteProcessPeriodDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateProcessPeriodDto command)
    {
        var item = new ProcessPeriod(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            FormDefinitionId = command.FormDefinitionId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditProcessPeriodDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new ProcessPeriod(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            FormDefinitionId = command.FormDefinitionId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteProcessPeriodDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
