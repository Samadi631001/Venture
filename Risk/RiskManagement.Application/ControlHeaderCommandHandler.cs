using Epc.Company.Query;
using RiskManagement.Application.Contracts.ControlHeader;
using RiskManagement.Domain.ControlHeaderAgg;
using RiskManagement.Domain.ControlHeaderAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ControlHeaderCommandHandler(IPositionContext current, IControlHeaderRepository repository, IControlHeaderService service)
    : ICommandHandlerAsync<CreateControlHeaderDto, Result<Guid>>,
      ICommandHandlerAsync<EditControlHeaderDto, Result<bool>>,
      ICommandHandlerAsync<DeleteControlHeaderDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateControlHeaderDto command)
    {
        var item = new ControlHeader
        {
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            Date = command.Date?.Trim(),
            ProjectFkey = command.ProjectFkey,
            FlwProcessBoxFkey = command.FlwProcessBoxFkey,
            ProcessDorehHdrFkey = command.ProcessDorehHdrFkey,
            Number = command.Number,
            RiskDtlFkey = command.RiskDtlFkey,
            RiskHdrFkey = command.RiskHdrFkey
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditControlHeaderDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new ControlHeader
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            CreatedByUserGuid = current.UserGuid,
            Date = command.Date?.Trim(),
            ProjectFkey = command.ProjectFkey,
            FlwProcessBoxFkey = command.FlwProcessBoxFkey,
            ProcessDorehHdrFkey = command.ProcessDorehHdrFkey,
            Number = command.Number,
            RiskDtlFkey = command.RiskDtlFkey,
            RiskHdrFkey = command.RiskHdrFkey
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Date = candidate.Date;
        item.ProjectFkey = candidate.ProjectFkey;
        item.FlwProcessBoxFkey = candidate.FlwProcessBoxFkey;
        item.ProcessDorehHdrFkey = candidate.ProcessDorehHdrFkey;
        item.Number = candidate.Number;
        item.RiskDtlFkey = candidate.RiskDtlFkey;
        item.RiskHdrFkey = candidate.RiskHdrFkey;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteControlHeaderDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
