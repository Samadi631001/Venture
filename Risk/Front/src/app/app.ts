import {Component,signal} from '@angular/core';
import {FormsModule} from '@angular/forms';
import {request,Position,Item} from './services/risk-type.service';
@Component({selector:'app-root', imports:[FormsModule], templateUrl:'./app-shell/risk-types/list.html'})
export class App {
  units=signal<{guid:string;title:string}[]>([]);
  unitName(id:string){return this.units().find(u=>u.guid===id)?.title ?? 'واحد نامشخص';}
  positions=signal<Position[]>([]);
  rows=signal<Item[]>([]);
  busy=signal(false);
  error=signal('');
  selected?:Position;
  page='RiskType';
  pages=[{key:'RiskType',name:'انواع ریسک'},{key:'Probability',name:'احتمال'},{key:'Consequence',name:'پیامد'}];
  switchPage(key:string){
    this.page=key;
    if(this.selected) this.choose(this.selected);
  }
  draft:Item={id:0,title:'',revision:0};
  ngOnInit(){this.run(async()=>this.positions.set(await request<Position[]>('RiskType/positions')));}
  async run(action:()=>Promise<void>){
    if(this.busy()) return;
    this.busy.set(true);this.error.set('');
    try{ await action(); }
    catch(e){this.error.set(e instanceof Error?e.message:'خطای ارتباط');}
    finally{this.busy.set(false);}
  }
  reset(){this.draft={id:0,title:'',revision:0};}
  edit(row:Item){this.draft={...row};}
  choose(p:Position){this.selected=p;this.reset();this.rows.set([]);this.units.set([]);
    this.run(async()=>{
      if(this.page==='RiskType') this.units.set(await request<{guid:string;title:string}[]>('RiskType/units',p));
      await this.load();
    });}
  async load(){this.rows.set([]);this.rows.set(await request<Item[]>(this.page,this.selected));}
  save(){this.run(async()=>{await request(this.page,this.selected,'POST',this.draft);this.reset();await this.load();});}
  remove(row:Item){
    if(confirm('«'+row.title+'» حذف شود؟')) this.run(async()=>{
      await request(this.page+'/'+row.id+'?revision='+row.revision,this.selected,'DELETE');
      this.reset();await this.load();
    });
  }
}
