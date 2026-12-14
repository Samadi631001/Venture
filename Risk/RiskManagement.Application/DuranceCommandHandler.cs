using Epc.Company.Query;
using RiskManagement.Application.Contracts.Durance;
using RiskManagement.Domain.DuranceAgg;
using RiskManagement.Domain.DuranceAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class DuranceCommandHandler(IPositionContext current, IDuranceRepository repository, IDuranceService service)
    : ICommandHandlerAsync<CreateDuranceDto, Result<Guid>>,
      ICommandHandlerAsync<EditDuranceDto, Result<bool>>,
      ICommandHandlerAsync<DeleteDuranceDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateDuranceDto command)
    {
        var item = new Durance
        {
            PositionGuid = current.PositionGuid,
            DuranceDesc = command.DuranceDesc?.Trim(),
            DuranceNo = command.DuranceNo,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditDuranceDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new Durance
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            DuranceDesc = command.DuranceDesc?.Trim(),
            DuranceNo = command.DuranceNo,
            VentureType = command.VentureType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.DuranceDesc = candidate.DuranceDesc;
        item.DuranceNo = candidate.DuranceNo;
        item.VentureType = candidate.VentureType;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteDuranceDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
