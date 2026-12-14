using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponse;
using RiskManagement.Domain.VentureResponseAgg;
using RiskManagement.Domain.VentureResponseAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class VentureResponseCommandHandler(IPositionContext current, IVentureResponseRepository repository, IVentureResponseService service)
    : ICommandHandlerAsync<CreateVentureResponseDto, Result<Guid>>,
      ICommandHandlerAsync<EditVentureResponseDto, Result<bool>>,
      ICommandHandlerAsync<DeleteVentureResponseDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateVentureResponseDto command)
    {
        var item = new VentureResponse
        {
            PositionGuid = current.PositionGuid,
            ResponseDesc = command.ResponseDesc?.Trim(),
            ResponseType = command.ResponseType
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditVentureResponseDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new VentureResponse
        {
            Id = item.Id,
            PositionGuid = current.PositionGuid,
            ResponseDesc = command.ResponseDesc?.Trim(),
            ResponseType = command.ResponseType
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.ResponseDesc = candidate.ResponseDesc;
        item.ResponseType = candidate.ResponseType;
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteVentureResponseDto command)
    {
        var item = (await repository.FilterAsync(x => x!.Guid == command.Guid && x.PositionGuid == current.PositionGuid)).SingleOrDefault();
        if (item == null || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
