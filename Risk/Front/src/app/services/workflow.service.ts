import { Injectable } from '@angular/core';
import { ServiceBase } from './framework-services/service.base';

@Injectable({ providedIn: 'root' })
export class WorkflowService extends ServiceBase {
  constructor() { super('Workflow'); }

  markRead(guid: string, revision: number) {
    return this.httpService.post<boolean>(this.baseUrl + '/MarkRead/' + guid + '?revision=' + revision, {});
  }
}
