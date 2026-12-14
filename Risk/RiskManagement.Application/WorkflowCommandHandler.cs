using Epc.Company.Query;
using RiskManagement.Application.Contracts.Workflow;
using RiskManagement.Domain.WorkflowAgg;
using RiskManagement.Domain.WorkflowAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class WorkflowCommandHandler(IPositionContext current, IWorkflowRepository repository, IWorkflowService service, Domain.Shared.Notifications.IRealtimeNotifier notifier)
    : ICommandHandlerAsync<MarkWorkflowReadDto, Result<bool>>,
      ICommandHandlerAsync<CreateWorkflowDto, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateWorkflowDto command)
    {
        var now = DateTime.Now;
        var culture = System.Globalization.CultureInfo.GetCultureInfo("fa-IR");
        var item = new Workflow
        {
            PositionGuid = current.PositionGuid,
            TblFormsFkey = command.TblFormsFkey,
            TblMasterFkey = command.TblMasterFkey,
            TblDetailFkey = command.TblDetailFkey,
            FlwProcessBoxFkey = command.FlwProcessBoxFkey,
            Comment = command.Comment?.Trim(),
            TypeSend = command.TypeSend,
            ReceiverPositionGuid = command.ReceiverPositionGuid,
            SenderPositionGuid = current.PositionGuid,
            IsRead = false,
            Date = now.ToString("yyyy/MM/dd", culture),
            Time = now.ToString("HH:mm:ss", culture)
        };
        if (!await service.IsValidAsync(item)) return Result<Guid>.Failure(Guid.Empty, "اطلاعات یا ارتباطات معتبر نیستند.");
        await repository.CreateAsync(item);
        notifier.Enqueue(new("Workflow", "کارتابل ریسک", "ارجاع جدید", null, item.Guid, [], [item.ReceiverPositionGuid]));
        return Result<Guid>.Success(item.Guid);
    }

    public async Task<Result<bool>> Handle(MarkWorkflowReadDto command)
    {
        var now = DateTime.Now;
        var culture = System.Globalization.CultureInfo.GetCultureInfo("fa-IR");
        return await repository.MarkReadAsync(command.Guid, command.Revision, current.PositionGuid,
            now.ToString("yyyy/MM/dd", culture), now.ToString("HH:mm:ss", culture))
            ? Result<bool>.Success(true)
            : Result<bool>.Failure(false, "ارجاع تغییر کرده یا در کارتابل شما نیست.");
    }
}
