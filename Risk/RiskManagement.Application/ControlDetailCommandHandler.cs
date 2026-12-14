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
        var item = new ControlDetail
        {
            PositionGuid = current.PositionGuid,
            ControlHdrFkey = command.ControlHdrFkey,
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            ProjectDtlFkey = command.ProjectDtlFkey,
            Desc = command.Desc?.Trim(),
            Manabe = command.Manabe?.Trim(),
            ExecutorPositionGuid = command.ExecutorPositionGuid
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditControlDetailDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new ControlDetail
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            ControlHdrFkey = command.ControlHdrFkey,
            StartDate = command.StartDate?.Trim(),
            EndDate = command.EndDate?.Trim(),
            ProjectDtlFkey = command.ProjectDtlFkey,
            Desc = command.Desc?.Trim(),
            Manabe = command.Manabe?.Trim(),
            ExecutorPositionGuid = command.ExecutorPositionGuid
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.ControlHdrFkey = candidate.ControlHdrFkey;
        item.StartDate = candidate.StartDate;
        item.EndDate = candidate.EndDate;
        item.ProjectDtlFkey = candidate.ProjectDtlFkey;
        item.Desc = candidate.Desc;
        item.Manabe = candidate.Manabe;
        item.ExecutorPositionGuid = candidate.ExecutorPositionGuid;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteControlDetailDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
