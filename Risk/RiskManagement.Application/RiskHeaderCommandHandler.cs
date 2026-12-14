using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskHeader;
using RiskManagement.Domain.RiskHeaderAgg;
using RiskManagement.Domain.RiskHeaderAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskHeaderCommandHandler(IPositionContext current, IRiskHeaderRepository repository, IRiskHeaderService service)
    : ICommandHandlerAsync<CreateRiskHeaderDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskHeaderDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskHeaderDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskHeaderDto command)
    {
        var item = new RiskHeader
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            Date = command.Date?.Trim(),
            No = command.No,
            FlwProcessBoxFkey = command.FlwProcessBoxFkey,
            ProcessDorehHdrFkey = command.ProcessDorehHdrFkey,
            RiskFormsFkey = command.RiskFormsFkey,
            FormHdrOuterFkey = command.FormHdrOuterFkey,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskHeaderDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskHeader
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            Date = command.Date?.Trim(),
            No = command.No,
            FlwProcessBoxFkey = command.FlwProcessBoxFkey,
            ProcessDorehHdrFkey = command.ProcessDorehHdrFkey,
            RiskFormsFkey = command.RiskFormsFkey,
            FormHdrOuterFkey = command.FormHdrOuterFkey,
            UnitGuid = command.UnitGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Date = candidate.Date;
        item.No = candidate.No;
        item.FlwProcessBoxFkey = candidate.FlwProcessBoxFkey;
        item.ProcessDorehHdrFkey = candidate.ProcessDorehHdrFkey;
        item.RiskFormsFkey = candidate.RiskFormsFkey;
        item.FormHdrOuterFkey = candidate.FormHdrOuterFkey;
        item.UnitGuid = candidate.UnitGuid;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskHeaderDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
