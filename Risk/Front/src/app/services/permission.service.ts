import { Injectable } from '@angular/core';
import { ServiceBase } from './framework-services/service.base';
import { RequestConfig } from './framework-services/http.service';
import { getClientSettings } from '../core/auth/auth.config';

@Injectable({ providedIn: 'root' })
export class PermissionService extends ServiceBase {
  constructor() {
    super('Permission', 'um');
  }

  getPositionPermissions(positionGuid: string) {
    const request = { clientId: getClientSettings().client_id, positionGuid };
    return this.httpService.post<string>(`${this.baseUrl}/GetPositionPermissions`, request,
      new RequestConfig({ noValidate: true }), false);
  }
}
