import { Injectable } from '@angular/core';
import { ServiceBase } from './framework-services/service.base';

@Injectable({ providedIn: 'root' })
export class UserService extends ServiceBase {
  constructor() {
    super('User', 'um');
  }

  getCurrentSession() {
    const path = `${this.baseUrl}/GetCurrentSession`;
    return this.httpService.get<any>(path);
  }

  hasActiveSession(searchModel: {} | undefined) {
    const path = `${this.baseUrl}/hasActiveSession`;
    return this.httpService.getWithParams<any>(path, searchModel);
  }

  hasClientAccess(clientId: string | undefined) {
    const path = `${this.baseUrl}/HasClientAccess`;
    return this.httpService.get<any>(path, clientId);
  }
}
