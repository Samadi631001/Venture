
// ═══════════════════════════════════════════════════════════════════════════
//  محیط عملیاتی — آدرس‌ها را مطابق سرورهای خود تنظیم کنید
// ═══════════════════════════════════════════════════════════════════════════
const ssoAuthenticationFlow: 'code' | 'password' = 'code';

const serviceEndpoint = window.location.origin;
const userManagementEndpoint = 'https://users.example.invalid';
const identityEndpoint = 'https://sso.example.invalid';
const fileManagementEndpoint = 'https://files.example.invalid';
const selfEndpoint = window.location.origin;

const systemGuid = '';
const boardCategoryGuid = '';
const defaultFollowerGuid = '';
const defaultFollowerPositionGuid = '';
const committeeGuid = '';

export function getServiceUrl() { return `${serviceEndpoint}/api/`; }
export function getFileManagementUrl() { return `${fileManagementEndpoint}/api/`; }
export function getUserManagementUrl() { return `${userManagementEndpoint}/api/`; }
export function getIdentityUrl() { return `${identityEndpoint}/api/`; }
export function getLoginUrl() { return `${identityEndpoint}/connect/token`; }

export const environment = {
    appVersion: '2.0.0',
    production: true,
    identityEndpoint,
    selfEndpoint,
    systemGuid,
    ssoAuthenticationFlow,
    fileManagementEndpoint,
    boardCategoryGuid,
    defaultFollowerGuid,
    defaultFollowerPositionGuid,
    committeeGuid,
    getServiceUrl,
    getFileManagementUrl,
    getUserManagementUrl,
    getIdentityUrl,
    getLoginUrl,

    /** تنظیمات OIDC (oidc-client-ts + PKCE). کلاینت در SSO public است؛ secret لازم نیست. */
    auth: {
        clientId: 'RiskManage',
        scope: 'openid profile UserManagementApi FileManagementApi RiskApi',
        /** باید دقیقاً با RedirectUris ثبت‌شده در SSO یکی باشد: {system.Url}/challenge */
        redirectPath: '/#/challenge',
        /** فاصله بررسی نشست SSO (میلی‌ثانیه) */
        sessionCheckIntervalMs: 120_000,
    },

    /** سرویس‌هایی که توکن به آن‌ها ارسال می‌شود (هیچ‌وقت توکن به آدرس دیگری فرستاده نمی‌شود) */
    apiEndpoints: [serviceEndpoint, userManagementEndpoint, identityEndpoint, fileManagementEndpoint],
};
