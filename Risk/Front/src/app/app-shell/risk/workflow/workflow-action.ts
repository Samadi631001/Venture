import {Component, ElementRef, inject, output, signal, viewChild, DestroyRef} from '@angular/core';
import {takeUntilDestroyed} from '@angular/core/rxjs-interop';
import {FormsModule} from '@angular/forms';
import {finalize,forkJoin} from 'rxjs';
import {stages,WorkflowStatus,WorkflowOption} from '../../../core/models/WorkflowStatus';
import {WorkflowService} from '../../../services/workflow.service';
import {SessionStore} from '../../../core/auth/session.store';

@Component({
  selector:'app-workflow-action',standalone:true,imports:[FormsModule],
  templateUrl:'./workflow-action.html',styleUrl:'./workflow-action.css'
})
export class WorkflowActionComponent {
  private service=inject(WorkflowService);
  private destroy=inject(DestroyRef);
  private session=inject(SessionStore);
  private dialog=viewChild.required<ElementRef<HTMLDialogElement>>('dialog');
  readonly changed=output<void>();
  readonly status=signal<WorkflowStatus|null>(null);
  readonly busy=signal(false);
  readonly error=signal('');
  readonly stages=stages;
  readonly actions:Record<string,string>={send:'ارسال',return:'عودت',archive:'بایگانی',committee:'طرح در کمیته',monitor:'پایش مجدد'};
  positions:{guid:string;title:string;unitGuid:string|null;unitTitle:string|null}[]=[];
  selected:WorkflowOption|null=null;
  receiver:string|null=null;
  period:number|null=null;
  comment='';

  position(id:string){
    const p=this.positions.find(x=>x.guid===id);
    return p?p.title+(p.unitTitle?' · '+p.unitTitle:''):this.session.active()?.positionGuid===id?'سمت جاری':'سمت قبلی';
  }
  get candidates(){
    const unit=this.status()?.flow.document.unit;
    return this.positions.filter(p=>p.guid!==this.session.active()?.positionGuid &&
      (![2,3].includes(this.selected?.stage??0)||!unit||p.unitGuid===unit));
  }
  open(kind:string,guid:string){
    if(this.busy())return;
    this.error.set('');
    this.status.set(null);
    this.comment='';
    this.busy.set(true);
    this.dialog().nativeElement.showModal();
    forkJoin({state:this.service.status(kind,guid),positions:this.service.positions()})
      .pipe(takeUntilDestroyed(this.destroy),finalize(()=>this.busy.set(false)))
      .subscribe({next:({state,positions})=>{
        this.positions=positions;
        this.choose(state.options.find(o=>o.action==='send')??(state.options.length===1?state.options[0]:null));
        this.status.set(state);
      },error:e=>this.error.set(e.message||'دریافت گردش سند ناموفق بود.')});
  }
  choose(option:WorkflowOption|null){
    this.selected=option;
    this.receiver=option?.receiver??null;
    this.period=null;
    this.error.set('');
  }
  submit(){
    const state=this.status(), option=this.selected;
    if(!option||!state||this.busy()||!this.receiver)return;
    this.busy.set(true);
    this.service.process(state,option.action,this.receiver,this.comment.trim(),this.period)
      .pipe(takeUntilDestroyed(this.destroy),finalize(()=>this.busy.set(false)))
      .subscribe({next:()=>{this.dialog().nativeElement.close();this.changed.emit();},
        error:e=>this.error.set(e.message||'ثبت اقدام ناموفق بود.')});
  }
}
