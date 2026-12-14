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
        var item = new FormDefinition
        {
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditFormDefinitionDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new FormDefinition
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Desc = candidate.Desc;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteFormDefinitionDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
