using Epc.Company.Query;
using RiskManagement.Application.Contracts.FormDefinition;
using RiskManagement.Domain.FormDefinitionAgg;
using RiskManagement.Domain.FormDefinitionAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class FormDefinitionCommandHandler(IPositionContext current, IFormDefinitionRepository repository, IFormDefinitionService service)
    : ICommandHandlerAsync<CreateFormDefinitionDto, Result<Guid>>,
      ICommandHandlerAsync<EditFormDefinitionDto, Result<bool>>,
      ICommandHandlerAsync<DeleteFormDefinitionDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateFormDefinitionDto command)
    {
        var item = new FormDefinition(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditFormDefinitionDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new FormDefinition(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteFormDefinitionDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
