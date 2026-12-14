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
        var item = new VentureAgent
        {
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            VentureFkey = command.VentureFkey,
            AgentRiskTypeInsideId = command.AgentRiskTypeInsideId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureAgentDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureAgent
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Desc = command.Desc?.Trim(),
            VentureFkey = command.VentureFkey,
            AgentRiskTypeInsideId = command.AgentRiskTypeInsideId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Desc = candidate.Desc;
        item.VentureFkey = candidate.VentureFkey;
        item.AgentRiskTypeInsideId = candidate.AgentRiskTypeInsideId;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureAgentDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
