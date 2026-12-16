import { Injectable } from '@angular/core';
import { ServiceBase } from './framework-services/service.base';
import { RequestConfig } from './framework-services/http.service';
import type { Position } from '../core/auth/session.store';

@Injectable({ providedIn: 'root' })
export class DelegationService extends ServiceBase {
  constructor() {
    super('Delegation', 'um');
  }

  getActiveDelegationsForDelegatee(body: { userGuid: string; positionGuid: string }) {
    const path = `${this.baseUrl}/GetActiveDelegationsForDelegatee`;
    return this.httpService.post<Position[]>(path, body, new RequestConfig({ noValidate: true }), false);
  }

  getDelegationPermissions(body: { delegationId: number; clientId: string }) {
    const path = `${this.baseUrl}/GetDelegationPermissions`;
    return this.httpService.post<string>(path, body, new RequestConfig({ noValidate: true }), false);
  }
}
