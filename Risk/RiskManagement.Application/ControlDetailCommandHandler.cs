using Epc.Company.Query;
using RiskManagement.Application.Contracts.ControlDetail;
using RiskManagement.Domain.ControlDetailAgg;
using RiskManagement.Domain.ControlDetailAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ControlDetailCommandHandler(IPositionContext current, IControlDetailRepository repository, IControlDetailService service)
    : ICommandHandlerAsync<CreateControlDetailDto, Result<Guid>>,
      ICommandHandlerAsync<EditControlDetailDto, Result<bool>>,
      ICommandHandlerAsync<DeleteControlDetailDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateControlDetailDto command)
    {
        var item = new ControlDetail(current.UserGuid, current.PositionGuid)
        {
            ControlHeaderId = command.ControlHeaderId,
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            ProjectDetailId = command.ProjectDetailId,
            Description = command.Description?.Trim(),
            Resources = command.Resources?.Trim(),
            ExecutorPositionGuid = command.ExecutorPositionGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditControlDetailDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new ControlDetail(current.UserGuid, current.PositionGuid)
        {
            ControlHeaderId = command.ControlHeaderId,
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            ProjectDetailId = command.ProjectDetailId,
            Description = command.Description?.Trim(),
            Resources = command.Resources?.Trim(),
            ExecutorPositionGuid = command.ExecutorPositionGuid
        };
        if (!await service.IsValidAsync(candidate, item.Id)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteControlDetailDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
