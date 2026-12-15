import { getServiceUrl } from '../../environments/environment';
import { WorkflowStatus } from '../core/models/WorkflowStatus';
import { Injectable } from '@angular/core';
import { ServiceBase } from './framework-services/service.base';

@Injectable({ providedIn: 'root' })
export class WorkflowService extends ServiceBase {
  constructor() {
    super('Workflow');
  }

  markRead(guid: string, revision: number) {
    return this.httpService.post<boolean>(this.baseUrl + '/MarkRead/' + guid + '?revision=' + revision, {});
  }

  status(kind: string, guid: string) {
    return this.httpService.get<WorkflowStatus>(this.baseUrl + '/Status/' + encodeURIComponent(kind), guid);
  }

  process(
    status: WorkflowStatus,
    action: string,
    receiver: string | null,
    comment: string,
    periodId: number | null,
  ) {
    const { kind, guid, sequence, document } = status.flow;
    return this.httpService.post<string>(this.baseUrl + '/Process', {
      kind,
      guid,
      sequence,
      revision: document.revision,
      action,
      receiver,
      comment,
      periodId,
    });
  }

  positions() {
    return this.httpService.getAll<
      { guid: string; title: string; unitGuid: string | null; unitTitle: string | null }[]
    >(getServiceUrl() + 'RiskAccess/OrganizationPositions');
  }
}
