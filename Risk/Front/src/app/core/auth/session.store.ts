import { computed, Injectable, signal } from '@angular/core';
import { Main_USER_ID } from '../types/configuration';
import { OIDC_STORAGE_PREFIX } from './auth.config';

export interface Position {
  id: number;
  userGuid: string;
  positionGuid: string;
  position: string;
  userName: string;
  isDelegate: boolean;
}

export function normalizeUserId(value: unknown): string {
  return String(value ?? '').trim().replace(/[{}]/g, '').toLowerCase();
}

@Injectable({ providedIn: 'root' })
export class SessionStore {
  readonly active = signal<Position | null>(null);
  readonly permissions = signal<ReadonlySet<string> | null>(null);
  readonly hasPermissionsLoaded = computed(() => this.permissions() !== null);
  readonly tokenPositionGuid = signal('');
  readonly tokenUserGuid = signal('');
  readonly userGuid = computed(() => this.active()?.userGuid ?? this.tokenUserGuid());
  readonly positionGuid = computed(() => this.active()?.positionGuid ?? '');
  readonly positionName = computed(() => this.active()?.position ?? '');
  readonly isDelegate = computed(() => !!this.active()?.isDelegate);
  readonly sessionGuid = signal('');
  readonly isSuperAdmin = computed(() => false);

  initFromClaims(profile: Record<string, unknown>, accessToken: string): void {
    // These values only select the initial UI context. The API validates the signed token and delegation.
    let claims: Record<string, unknown> = {};
    try {
      const payload = accessToken.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
      claims = JSON.parse(atob(payload)) ?? {};
    } catch { /* Opaque tokens use the OIDC profile. */ }
    const id = normalizeUserId(claims['id'] || profile['id'] || claims['sub'] || profile['sub']);
    this.tokenPositionGuid.set(normalizeUserId(claims['activatedPosition'] || profile['activatedPosition']));
    this.tokenUserGuid.set(id);
    if (id) localStorage.setItem(Main_USER_ID, id);
  }

  setPermissions(keys: string[]): void {
    this.permissions.set(new Set(keys));
  }

  hasPermission(permission: string): boolean {
    return this.permissions()?.has(permission) ?? false;
  }

  hasAnyPermission(needed: string | readonly string[] | null | undefined): boolean {
    if (!needed) return true;
    return typeof needed === 'string' ? this.hasPermission(needed) : needed.some(key => this.hasPermission(key));
  }

  clear(): void {
    this.permissions.set(null);
    this.active.set(null);
    this.tokenPositionGuid.set('');
    this.tokenUserGuid.set('');
    this.sessionGuid.set('');
  }

  purgeAllUserState(): void {
    if (localStorage.getItem(Main_USER_ID) === this.tokenUserGuid()) localStorage.removeItem(Main_USER_ID);
    this.clear();
    for (const key of Object.keys(sessionStorage)) {
      if (key.startsWith(OIDC_STORAGE_PREFIX + 'user.') || key.startsWith('risk.auth.')) sessionStorage.removeItem(key);
    }
  }
}
