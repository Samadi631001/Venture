using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentificationControlComment;
using RiskManagement.Domain.IdentificationControlCommentAgg;
using RiskManagement.Domain.IdentificationControlCommentAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class IdentificationControlCommentCommandHandler(IPositionContext current, IIdentificationControlCommentRepository repository, IIdentificationControlCommentService service)
    : ICommandHandlerAsync<CreateIdentificationControlCommentDto, Result<Guid>>,
      ICommandHandlerAsync<EditIdentificationControlCommentDto, Result<bool>>,
      ICommandHandlerAsync<DeleteIdentificationControlCommentDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateIdentificationControlCommentDto command)
    {
        var item = new IdentificationControlComment(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            RiskIdentificationId = command.RiskIdentificationId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditIdentificationControlCommentDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new IdentificationControlComment(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            RiskIdentificationId = command.RiskIdentificationId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteIdentificationControlCommentDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
