import {inject} from '@angular/core';
import {HttpInterceptorFn} from '@angular/common/http';
import {from,switchMap} from 'rxjs';
import {SessionStore} from '../auth/session.store';
import {token} from '../auth';
import {environment} from '../../../environments/environment';
export const authInterceptor:HttpInterceptorFn=(req,next)=>{
  if(!req.url.startsWith('/api/')) return next(req);
  const p=inject(SessionStore).active();
  return from(token()).pipe(switchMap(access=>{
    const headers:Record<string,string>={'Client-Id':environment.client_id,Authorization:'Bearer '+access};
    if(p){headers['X-Position-Guid']=p.positionGuid;headers['X-Acting-User']=p.userGuid;}
    return next(req.clone({setHeaders:headers}));
  }));
};
