using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureAgent;
using RiskManagement.Domain.VentureAgentAgg;
using RiskManagement.Domain.VentureAgentAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureAgentCommandHandler(IPositionContext current, IVentureAgentRepository repository, IVentureAgentService service)
    : ICommandHandlerAsync<CreateVentureAgentDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureAgentDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureAgentDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureAgentDto command)
    {
        var item = new VentureAgent(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            VentureId = command.VentureId,
            AgentRiskTypeInsideId = command.AgentRiskTypeInsideId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureAgentDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureAgent(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            VentureId = command.VentureId,
            AgentRiskTypeInsideId = command.AgentRiskTypeInsideId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureAgentDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
