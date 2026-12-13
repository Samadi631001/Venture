import {Injectable, signal} from '@angular/core';
export interface Position {userGuid:string;positionGuid:string;position:string;userName:string;isDelegate:boolean}
@Injectable({providedIn:'root'})
export class SessionStore {
  active=signal<Position|null>(null);
  permissions=signal<string[]|null>(null);
  hasPermissionsLoaded=()=>this.permissions()!==null;
  isSuperAdmin=()=>false;
  hasAnyPermission(needed:string|string[]|undefined|null){
    const permissions=this.permissions()??[];
    return !needed || (Array.isArray(needed)?needed:[needed]).some(key=>permissions.includes(key));
  }
}
