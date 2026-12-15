import { Injectable, inject, signal, computed } from '@angular/core';
import { Subject, Subscription } from 'rxjs';
import type { HubConnection } from '@microsoft/signalr';
import { SessionStore } from '../core/auth/session.store';
import { AuthService } from '../core/auth/auth.service';
import { getServiceUrl } from '../../environments/environment';
import { WorkflowService } from './workflow.service';
import { Workflow } from '../core/models/Workflow';
import { ToastService } from './framework-services/toast.service';

@Injectable({ providedIn: 'root' })
export class InboxService {
  private auth = inject(AuthService);
  private session = inject(SessionStore);
  private workflow = inject(WorkflowService);
  private toast = inject(ToastService);
  private hub?: HubConnection;
  private request?: Subscription;
  readonly rows = signal<Workflow[]>([]);
  readonly arrivals = new Subject<void>();
  readonly unread = computed(() =>
    this.rows().filter((x) => x.receiverPositionGuid === this.session.active()?.positionGuid && !x.isRead),
  );
  disconnect() {
    this.request?.unsubscribe();
    const previous = this.hub;
    this.hub = undefined;
    void previous?.stop();
    this.rows.set([]);
  }
  refresh() {
    if (!this.session.hasAnyPermission('Workflow.Read')) return;
    this.request?.unsubscribe();
    this.request = this.workflow
      .getList<Workflow[]>()
      .subscribe({
        next: (rows) => this.rows.set(rows),
        error: () => this.toast.error('دریافت کارتابل ناموفق بود.'),
      });
  }
  async connect() {
    const p = this.session.active();
    if (!p || !this.session.hasAnyPermission('Workflow.Read')) return;
    this.refresh();
    const query = new URLSearchParams({ positionGuid: p.positionGuid, actingUser: p.userGuid });
    const { HubConnectionBuilder, LogLevel } = await import('@microsoft/signalr');
    if (this.session.active() !== p) return;
    const hub = new HubConnectionBuilder()
      .withUrl(new URL('../hubs/notifications', getServiceUrl()).href + '?' + query, {
        accessTokenFactory: () => this.auth.accessToken() ?? '',
      })
      .configureLogging(LogLevel.None)
      .withAutomaticReconnect()
      .build();
    this.hub = hub;
    const reload = () => {
      if (this.hub === hub) {
        this.refresh();
        this.arrivals.next();
      }
    };
    hub.on('notification', () => {
      if (this.hub === hub) {
        this.toast.success('ارجاع جدید در کارتابل شما ثبت شد.');
        reload();
      }
    });
    hub.onreconnected(reload);
    void hub.start().catch(() => {
      if (this.hub === hub) this.toast.error('اعلان زنده در دسترس نیست. کارتابل را به‌روزرسانی کنید.');
    });
  }
}
