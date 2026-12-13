import {token} from '../core/auth';
export interface Position {userGuid:string;positionGuid:string;position:string;userName:string;isDelegate:boolean}
export interface Item {id:number;title:string;revision:number;unitGuid?:string;abbreviation?:string;number?:number|null;latinDesc?:string;comment?:string}
export function request<T>(path:string,p?:Position):Promise<T>;
export function request(path:string,p:Position|undefined,method:string,item?:Item):Promise<void>;
export async function request(path:string, p?:Position, method='GET', item?:Item):Promise<unknown>{
  const headers = new Headers({'Authorization':'Bearer '+await token(),'Content-Type':'application/json'});
  if(p){
    headers.set('X-Position-Guid',p.positionGuid);
    headers.set('X-Acting-User',p.userGuid);
  }
  const res = await fetch('/api/'+path,{headers,method,body:JSON.stringify(item),cache:'no-store'});
  if(!res.ok) throw Error(res.status===403?'دسترسی این سمت تأیید نشد.':res.status===409?'مقدار تکراری، رکورد تغییرکرده یا در حال استفاده است. فهرست را تازه کنید.':'درخواست انجام نشد. اتصال و ورود را بررسی کنید.');
  if(method==="GET") return res.json(); return;
}
