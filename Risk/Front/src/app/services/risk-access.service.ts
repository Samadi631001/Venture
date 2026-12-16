import { Injectable } from '@angular/core';
import { ServiceBase } from './framework-services/service.base';
import type { Position } from '../core/auth/session.store';

@Injectable({ providedIn: 'root' })
export class RiskAccessService extends ServiceBase {
  constructor() {
    super('RiskAccess');
  }

  getUnits() {
    return this.httpService.getAll<{ guid: string; title: string }[]>(this.baseUrl + '/Units');
  }

  getOrganizationPositions() {
    return this.httpService.getAll<
      { guid: string; title: string; unitGuid: string | null; unitTitle: string | null }[]
    >(this.baseUrl + '/OrganizationPositions');
  }

  getPositions() {
    return this.httpService.getAll<Position[]>(this.baseUrl + '/Positions');
  }

  getPermissions() {
    return this.httpService.getAll<string[]>(this.baseUrl + '/Permissions');
  }
}
