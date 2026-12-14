using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateUnit;
using RiskManagement.Domain.EnvironmentalTemplateUnitAgg;
using RiskManagement.Domain.EnvironmentalTemplateUnitAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class EnvironmentalTemplateUnitCommandHandler(IPositionContext current, IEnvironmentalTemplateUnitRepository repository, IEnvironmentalTemplateUnitService service)
    : ICommandHandlerAsync<CreateEnvironmentalTemplateUnitDto, Result<Guid>>,
      ICommandHandlerAsync<EditEnvironmentalTemplateUnitDto, Result<bool>>,
      ICommandHandlerAsync<DeleteEnvironmentalTemplateUnitDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateEnvironmentalTemplateUnitDto command)
    {
        var item = new EnvironmentalTemplateUnit(current.UserGuid, current.PositionGuid)
        {
            ProcessType = command.ProcessType,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditEnvironmentalTemplateUnitDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new EnvironmentalTemplateUnit(current.UserGuid, current.PositionGuid)
        {
            ProcessType = command.ProcessType,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteEnvironmentalTemplateUnitDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
