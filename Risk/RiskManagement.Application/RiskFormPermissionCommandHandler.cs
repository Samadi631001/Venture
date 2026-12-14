using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskFormPermission;
using RiskManagement.Domain.RiskFormPermissionAgg;
using RiskManagement.Domain.RiskFormPermissionAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskFormPermissionCommandHandler(IPositionContext current, IRiskFormPermissionRepository repository, IRiskFormPermissionService service)
    : ICommandHandlerAsync<CreateRiskFormPermissionDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskFormPermissionDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskFormPermissionDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskFormPermissionDto command)
    {
        var item = new RiskFormPermission(current.UserGuid, current.PositionGuid)
        {
            RiskAssessmentFormId = command.RiskAssessmentFormId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskFormPermissionDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskFormPermission(current.UserGuid, current.PositionGuid)
        {
            RiskAssessmentFormId = command.RiskAssessmentFormId
        };
        if (!await service.IsValidAsync(candidate, item.Id)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskFormPermissionDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
