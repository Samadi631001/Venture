using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessStep;
using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.ProcessStepAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ProcessStepCommandHandler(IPositionContext current, IProcessStepRepository repository, IProcessStepService service)
    : ICommandHandlerAsync<CreateProcessStepDto, Result<Guid>>,
      ICommandHandlerAsync<EditProcessStepDto, Result<bool>>,
      ICommandHandlerAsync<DeleteProcessStepDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateProcessStepDto command)
    {
        var item = new ProcessStep(current.UserGuid, current.PositionGuid)
        {
            FirstDescription = command.FirstDescription?.Trim(),
            SecondDescription = command.SecondDescription?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditProcessStepDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new ProcessStep(current.UserGuid, current.PositionGuid)
        {
            FirstDescription = command.FirstDescription?.Trim(),
            SecondDescription = command.SecondDescription?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteProcessStepDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
