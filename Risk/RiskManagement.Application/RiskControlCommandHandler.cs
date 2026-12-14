using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskControl;
using RiskManagement.Domain.RiskControlAgg;
using RiskManagement.Domain.RiskControlAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskControlCommandHandler(IPositionContext current, IRiskControlRepository repository, IRiskControlService service)
    : ICommandHandlerAsync<CreateRiskControlDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskControlDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskControlDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskControlDto command)
    {
        var item = new RiskControl
        {
            PositionGuid = current.PositionGuid,
            PType = command.PType,
            Comment = command.Comment?.Trim(),
            TblMasterFkey = command.TblMasterFkey,
            RiskAnalizeFkey = command.RiskAnalizeFkey,
            RiskMainFkey = command.RiskMainFkey
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskControlDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskControl
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            PType = command.PType,
            Comment = command.Comment?.Trim(),
            TblMasterFkey = command.TblMasterFkey,
            RiskAnalizeFkey = command.RiskAnalizeFkey,
            RiskMainFkey = command.RiskMainFkey
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.PType = candidate.PType;
        item.Comment = candidate.Comment;
        item.TblMasterFkey = candidate.TblMasterFkey;
        item.RiskAnalizeFkey = candidate.RiskAnalizeFkey;
        item.RiskMainFkey = candidate.RiskMainFkey;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskControlDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
