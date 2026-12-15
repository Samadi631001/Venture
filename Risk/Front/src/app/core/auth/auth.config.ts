import { UserManagerSettings, WebStorageStateStore } from 'oidc-client-ts';
import { environment } from '../../../environments/environment';

/** پیشوند کلیدهای oidc در sessionStorage (هنگام پاک‌سازی وضعیت کاربر نباید حذف شوند) */
export const OIDC_STORAGE_PREFIX = 'risk.oidc.';

/** آدرس بازگشت از SSO؛ باید با RedirectUris کلاینت در SSO یکسان باشد. */
export function getRedirectUri(): string {
  return `${environment.selfEndpoint}${environment.auth.redirectPath}`;
}

/**
 * تنظیمات oidc-client-ts
 * ─────────────────────────────────────────────────────────────────────────
 * • Authorization Code + PKCE (پیش‌فرض oidc-client-ts) — کلاینت در SSO با RequireClientSecret=false
 *   تعریف شده؛ قبلاً client_secret داخل باندل جاوااسکریپت بود که هم ناامن بود و هم بی‌اثر.
 * • 🔒 توکن و state در sessionStorage نگه‌داری می‌شوند (نه localStorage). قبلاً با بستن مرورگر توکن
 *   کاربر قبلی می‌ماند و نفر بعدی که در SSO با حساب خودش وارد می‌شد، با توکن او به سامانه می‌آمد
 *   (ورود به جای دیگری). حالا با بستن مرورگر/تب توکن از بین می‌رود و هر تب جدید با نشست فعلی SSO
 *   (بدون پرسیدن رمز) توکن خودش را می‌گیرد.
 * • Silent renew غیرفعال است چون در SSO آدرس silent_redirect_uri ثبت نشده و Refresh Token
 *   هم فعال نیست؛ با انقضای توکن کاربر با حفظ مسیر فعلی دوباره به SSO هدایت می‌شود (بدون
 *   وارد کردن رمز، چون کوکی SSO معتبر است).
 */
export function buildUserManagerSettings(): UserManagerSettings {
  return {
    authority: environment.identityEndpoint,
    client_id: environment.auth.clientId,
    redirect_uri: getRedirectUri(),
    post_logout_redirect_uri: environment.selfEndpoint,
    response_type: 'code',
    scope: environment.auth.scope,
    loadUserInfo: true,
    filterProtocolClaims: true,
    automaticSilentRenew: false,
    monitorSession: false,
    accessTokenExpiringNotificationTimeInSeconds: 120,
    userStore: new WebStorageStateStore({ store: window.sessionStorage, prefix: OIDC_STORAGE_PREFIX + 'user.' }),
    stateStore: new WebStorageStateStore({ store: window.sessionStorage, prefix: OIDC_STORAGE_PREFIX + 'state.' }),
  };
}

/** برای سازگاری با کدهای قدیمی که getClientSettings().client_id را می‌خوانند. */
export function getClientSettings(): { client_id: string; authority: string; redirect_uri: string } {
  return {
    client_id: environment.auth.clientId,
    authority: environment.identityEndpoint,
    redirect_uri: getRedirectUri(),
  };
}
