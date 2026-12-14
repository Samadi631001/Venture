using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskForm;
using RiskManagement.Domain.RiskFormAgg;
using RiskManagement.Domain.RiskFormAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class RiskFormCommandHandler(IPositionContext current, IRiskFormRepository repository, IRiskFormService service)
    : ICommandHandlerAsync<CreateRiskFormDto, Result<Guid>>,
      ICommandHandlerAsync<EditRiskFormDto, Result<bool>>,
      ICommandHandlerAsync<DeleteRiskFormDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateRiskFormDto command)
    {
        var item = new RiskForm
        {
            PositionGuid = current.PositionGuid,
            Name = command.Name?.Trim()
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditRiskFormDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new RiskForm
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            Name = command.Name?.Trim()
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Name = candidate.Name;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteRiskFormDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
