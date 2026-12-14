using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentificationManagementComment;
using RiskManagement.Domain.IdentificationManagementCommentAgg;
using RiskManagement.Domain.IdentificationManagementCommentAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class IdentificationManagementCommentCommandHandler(IPositionContext current, IIdentificationManagementCommentRepository repository, IIdentificationManagementCommentService service)
    : ICommandHandlerAsync<CreateIdentificationManagementCommentDto, Result<Guid>>,
      ICommandHandlerAsync<EditIdentificationManagementCommentDto, Result<bool>>,
      ICommandHandlerAsync<DeleteIdentificationManagementCommentDto, Result<bool>>
{
    public async Task<Result<Guid>> Handle(CreateIdentificationManagementCommentDto command)
    {
        var item = new IdentificationManagementComment(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            RiskIdentificationId = command.RiskIdentificationId
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(EditIdentificationManagementCommentDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        var candidate = new IdentificationManagementComment(current.UserGuid, current.PositionGuid)
        {
            Description = command.Description?.Trim(),
            RiskIdentificationId = command.RiskIdentificationId
        };
        if (!await service.IsValidAsync(candidate)) return Result<bool>.Failure(false, "اطلاعات یا ارتباطات معتبر نیستند.");
        item.Edit(current.UserGuid, candidate);
        repository.Update(item);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> Handle(DeleteIdentificationManagementCommentDto command)
    {
        var item = await repository.LoadAsync(command.Guid);
        if (item == null || item.PositionGuid != current.PositionGuid || item.Revision != command.Revision)
            return Result<bool>.Failure(false, "رکورد تغییر کرده یا در دسترس نیست.");
        repository.Delete(item);
        return Result<bool>.Success(true);
    }
}
