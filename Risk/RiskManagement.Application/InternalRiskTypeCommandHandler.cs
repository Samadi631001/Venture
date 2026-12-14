using Epc.Company.Query;
using RiskManagement.Application.Contracts.InternalRiskType;
using RiskManagement.Domain.InternalRiskTypeAgg;
using RiskManagement.Domain.InternalRiskTypeAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class InternalRiskTypeCommandHandler(IPositionContext current, IInternalRiskTypeRepository repository, IInternalRiskTypeService service)
    : ICommandHandlerAsync<CreateInternalRiskTypeDto, Result<Guid>>,
      ICommandHandlerAsync<EditInternalRiskTypeDto, Result<bool>>,
      ICommandHandlerAsync<DeleteInternalRiskTypeDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateInternalRiskTypeDto command)
    {
        var item = new InternalRiskType(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            Type = command.Type,
            RiskGroupName = command.RiskGroupName?.Trim(),
            Comment1 = command.Comment1?.Trim(),
            Comment2 = command.Comment2?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditInternalRiskTypeDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new InternalRiskType(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            Type = command.Type,
            RiskGroupName = command.RiskGroupName?.Trim(),
            Comment1 = command.Comment1?.Trim(),
            Comment2 = command.Comment2?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteInternalRiskTypeDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
