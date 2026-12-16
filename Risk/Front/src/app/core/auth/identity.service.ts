import { Injectable, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { getClientSettings } from './auth.config';
import { Position, SessionStore, normalizeUserId } from './session.store';
import { DelegationService } from '../../services/delegation.service';
import { PermissionService } from '../../services/permission.service';
import { InboxService } from '../../services/inbox.service';

@Injectable({ providedIn: 'root' })
export class IdentityService {
  private readonly session = inject(SessionStore);
  private readonly delegationService = inject(DelegationService);
  private readonly permissionService = inject(PermissionService);
  private readonly inbox = inject(InboxService);
  private readonly _options = signal<Position[]>([]);
  readonly options = this._options.asReadonly();
  readonly switching = signal(false);
  readonly error = signal('');

  async initialize(): Promise<void> {
    const userGuid = this.session.tokenUserGuid();
    const positionGuid = this.session.tokenPositionGuid();
    if (!userGuid || !positionGuid) throw new Error('Missing identity claims');
    const rows = await firstValueFrom(this.delegationService.getActiveDelegationsForDelegatee({
      userGuid, positionGuid
    }));
    const options = rows.filter(row => row.positionGuid && row.userGuid &&
      (row.isDelegate ? row.id > 0 : normalizeUserId(row.userGuid) === userGuid));
    this._options.set(options);
    const active = options.find(row => normalizeUserId(row.positionGuid) === positionGuid &&
      normalizeUserId(row.userGuid) === userGuid)
      ?? options.find(row => normalizeUserId(row.positionGuid) === positionGuid)
      ?? options.find(row => !row.isDelegate)
      ?? options[0];
    if (active) await this.switchTo(active);
  }

  async switchTo(option: Position): Promise<void> {
    if (!this.options().includes(option)) throw new Error('Unknown position');
    if (this.switching()) return;
    this.switching.set(true);
    this.error.set('');
    this.inbox.disconnect();
    this.session.permissions.set(null);
    this.session.active.set(option);
    try {
      const raw = option.isDelegate
        ? await firstValueFrom(this.delegationService.getDelegationPermissions({
            delegationId: option.id, clientId: getClientSettings().client_id
          }))
        : await firstValueFrom(this.permissionService.getPositionPermissions(option.positionGuid));
      const keys = (raw ?? '').split(',').map(key => key.trim()).filter(Boolean);
      this.session.setPermissions(keys);
      void this.inbox.connect();
    } catch {
      this.session.active.set(null);
      this.error.set('دریافت مجوزهای سمت از سامانه کاربران انجام نشد. دوباره سمت را انتخاب کنید.');
    } finally {
      this.switching.set(false);
    }
  }
}
