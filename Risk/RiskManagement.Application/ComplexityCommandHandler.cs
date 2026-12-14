using Epc.Company.Query;
using RiskManagement.Application.Contracts.Complexity;
using RiskManagement.Domain.ComplexityAgg;
using RiskManagement.Domain.ComplexityAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class ComplexityCommandHandler(IPositionContext current, IComplexityRepository repository, IComplexityService service)
    : ICommandHandlerAsync<CreateComplexityDto, Result<Guid>>,
      ICommandHandlerAsync<EditComplexityDto, Result<bool>>,
      ICommandHandlerAsync<DeleteComplexityDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateComplexityDto command)
    {
        var item = new Complexity
        {
            PositionGuid = current.PositionGuid,
            ComplexityDesc = command.ComplexityDesc?.Trim(),
            ComplexityNo = command.ComplexityNo
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditComplexityDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new Complexity
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            ComplexityDesc = command.ComplexityDesc?.Trim(),
            ComplexityNo = command.ComplexityNo
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.ComplexityDesc = candidate.ComplexityDesc;
        item.ComplexityNo = candidate.ComplexityNo;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteComplexityDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
