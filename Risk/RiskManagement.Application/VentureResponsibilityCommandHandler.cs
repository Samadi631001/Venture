using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponsibility;
using RiskManagement.Domain.VentureResponsibilityAgg;
using RiskManagement.Domain.VentureResponsibilityAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureResponsibilityCommandHandler(IPositionContext current, IVentureResponsibilityRepository repository, IVentureResponsibilityService service)
    : ICommandHandlerAsync<CreateVentureResponsibilityDto, Result<Guid>>,
      ICommandHandlerAsync<DeleteVentureResponsibilityDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureResponsibilityDto command)
    {
        var item = new VentureResponsibility(current.UserGuid, current.PositionGuid);
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(DeleteVentureResponsibilityDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
