using Epc.Company.Query;
using RiskManagement.Application.Contracts.Workflow;
using RiskManagement.Domain.WorkflowAgg;
using RiskManagement.Domain.WorkflowAgg.Service;
using Epc.Application.Command;
namespace RiskManagement.Application;

public class WorkflowCommandHandler(IPositionContext current, IWorkflowRepository repository, IWorkflowService service, IOrganizationDirectory directory, IUserManagement users, Domain.Shared.Notifications.IRealtimeNotifier notifier)
    : ICommandHandlerAsync<ProcessWorkflowDto, Result<Guid>>,
      ICommandHandlerAsync<MarkWorkflowReadDto, Result<bool>>,
      ICommandHandlerAsync<CreateWorkflowDto, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateWorkflowDto command)
    {
        var now = DateTime.Now;
        var culture = System.Globalization.CultureInfo.GetCultureInfo("fa-IR");
        var item = new Workflow(current.UserGuid, current.PositionGuid)
        {
            FormDefinitionId = command.FormDefinitionId,
            MasterId = command.MasterId,
            DetailId = command.DetailId,
            ProcessStepId = command.ProcessStepId,
            Comment = command.Comment?.Trim(),
            SendType = command.SendType,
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

    public async Task<Result<Guid>> Handle(ProcessWorkflowDto command)
    {
        static Result<Guid> Fail(string message) => Result<Guid>.Failure(Guid.Empty,message);
        var flow = await repository.GetFlowAsync(command.Kind,command.Guid);
        if (flow == null || command.Revision != flow.Document.Revision || flow.Sequence != command.Sequence)
            return Fail("سند در دسترس نیست یا تغییر کرده است. دوباره آن را باز کنید.");
        if (!await current.IsGrantedAsync(["Workflow.Read"]) || !await current.IsGrantedAsync([flow.Permission]))
            return Fail("سمت شما مجوز این مرحله را ندارد.");
        var option = flow.Options(current.PositionGuid).SingleOrDefault(o=>o.Action==command.Action);
        if (option == null) return Fail(flow.Document.Blocker ?? "این اقدام مجاز نیست.");
        if (command.Comment?.Length > 500 || command.Action=="return" && string.IsNullOrWhiteSpace(command.Comment))
            return Fail("علت عودت را وارد کنید. حداکثر طول توضیحات ۵۰۰ حرف است.");
        if (option.Action=="monitor" ? !flow.Document.Periods.Any(p=>p.Id==command.PeriodId) : command.PeriodId!=null)
            return Fail("دوره پایش معتبر نیست.");
        var receiver = option.Receiver ?? command.Receiver ?? Guid.Empty;
        if (option.Receiver == null)
        {
            var target = (await directory.GetPositionsAsync(default)).FirstOrDefault(p=>p.Guid==receiver);
            if (target==null || receiver==Guid.Empty || receiver==current.PositionGuid ||
                option.Stage is 2 or 3 && flow.Document.Unit.HasValue && target.UnitGuid!=flow.Document.Unit)
                return Fail("سمت گیرنده را متناسب با واحد سند انتخاب کنید.");
        }
        var identity = new IdentityRow(Guid.Empty,receiver,"","",false,0);
        if (!await users.Allows(identity,"Workflow.Read",default) ||
            !await users.Allows(identity,flow.Kind+".Read",default) ||
            option.Stage!=4 && (!await users.Allows(identity,"Workflow.Write",default) ||
                !await users.Allows(identity,flow.PermissionFor(option.Stage),default)))
            return Fail("سمت انتخاب‌شده مجوز دریافت یا اقدام در مرحله مقصد را ندارد.");
        var now=DateTime.Now;
        var culture=System.Globalization.CultureInfo.GetCultureInfo("fa-IR");
        var item=new Workflow(current.UserGuid,current.PositionGuid)
        {
            DocumentGuid=flow.Guid, DocumentKind=flow.Kind, MasterId=flow.Document.Id,
            Sequence=flow.Sequence+1, Stage=option.Stage, Decision=option.Action, ProcessVersion=flow.Route.Version,
            TargetPeriodId=command.PeriodId, SenderPositionGuid=current.PositionGuid,
            ReceiverPositionGuid=receiver, IsRead=option.Stage==4, Comment=command.Comment?.Trim(),
            ReceivedDate=option.Stage==4 ? now.ToString("yyyy/MM/dd",culture) : null,
            ReceivedTime=option.Stage==4 ? now.ToString("HH:mm:ss",culture) : null,
            SendType=(short)(option.Action=="return"?1:0),
            Date=now.ToString("yyyy/MM/dd",culture), Time=now.ToString("HH:mm:ss",culture)
        };
        if (!await repository.PrepareStepAsync(flow,item)) return Fail("وضعیت سند یا دوره تغییر کرده است.");
        await repository.CreateAsync(item);
        notifier.Enqueue(new("Workflow","گردش سند",option.Title,null,item.Guid,[],[receiver]));
        return Result<Guid>.Success(item.Guid);
    }
}
