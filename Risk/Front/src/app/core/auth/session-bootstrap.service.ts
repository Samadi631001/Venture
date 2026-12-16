import { IdentityService } from './identity.service';
import { inject, Injectable, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { UserService } from '../../services/user.service';
import { AuthService } from './auth.service';
import { getClientSettings } from './auth.config';
import { SessionStore } from './session.store';

@Injectable({ providedIn: 'root' })
export class SessionBootstrapService {
  private readonly identity = inject(IdentityService);
  private readonly auth = inject(AuthService);
  private readonly session = inject(SessionStore);
  private readonly userService = inject(UserService);
  private clientAccess: boolean | null = null;
  private lastSessionCheck = 0;
  private sessionCheckPromise: Promise<boolean> | null = null;
  readonly error = signal('');

  async run(freshLogin: boolean): Promise<void> {
    if (!this.auth.isAuthenticated()) return;
    if (freshLogin) this.clientAccess = null;
    try {
      const current = await firstValueFrom(this.userService.getCurrentSession());
      if (!current?.sessionGuid) {
        if (freshLogin) await this.auth.logout();
        else await this.auth.relogin();
        return;
      }
      this.session.sessionGuid.set(current.sessionGuid);
      this.lastSessionCheck = Date.now();
    } catch {
      this.error.set('ارتباط با سامانه کاربران برقرار نشد. تنظیمات اتصال را بررسی کنید.');
      return;
    }

    if (!(await this.hasClientAccess())) return;
    if (!this.session.tokenUserGuid() || !this.session.tokenPositionGuid()) {
      this.error.set('شناسهٔ کاربر یا سمت فعال در توکن ورود موجود نیست. تنظیمات SSO را بررسی کنید.');
      return;
    }
    try {
      await this.identity.initialize();
    } catch {
      this.error.set('دریافت سمت‌ها و تفویض‌ها از سامانه کاربران انجام نشد.');
    }
  }

  async hasClientAccess(): Promise<boolean> {
    if (this.error()) return false;
    if (this.clientAccess !== null) return this.clientAccess;
    try {
      const result = await firstValueFrom(this.userService.hasClientAccess(getClientSettings().client_id));
      return this.clientAccess = !!result?.hasAccess;
    } catch {
      this.error.set('بررسی دسترسی سامانه انجام نشد.');
      return false;
    }
  }

  async isSessionActive(intervalMs: number): Promise<boolean> {
    if (!this.auth.accessToken()) return false;
    if (Date.now() - this.lastSessionCheck < intervalMs) return true;
    this.sessionCheckPromise ??= (async () => {
      try {
        const res = await firstValueFrom(this.userService.hasActiveSession({ sessionGuid: this.session.sessionGuid() }));
        if (res?.isActive) this.lastSessionCheck = Date.now();
        return !!res?.isActive;
      } catch {
        return !!this.auth.accessToken();
      } finally {
        this.sessionCheckPromise = null;
      }
    })();
    return this.sessionCheckPromise;
  }
}
