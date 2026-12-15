import { getServiceUrl } from '../../environments/environment';
import { menu } from './menu';
import { InboxService } from '../services/inbox.service';
import { HeaderComponent } from './header/header';
import { SidebarComponent } from './sidebar/sidebar';
import { BreadcrumbComponent } from './breadcrumb/breadcrumb';
import { BreadcrumbService } from '../services/framework-services/breadcrumb.service';
import { Router, NavigationEnd } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Component, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RouterOutlet } from '@angular/router';
import { HttpService } from '../services/framework-services/http.service';
import { Position, SessionStore } from '../core/auth/session.store';
@Component({
  selector: 'app-shell',
  templateUrl: './app-shell.html',
  styleUrl: './app-shell.css',
  imports: [RouterOutlet, SidebarComponent, HeaderComponent, BreadcrumbComponent],
})
export class AppShellComponent {
  readonly session = inject(SessionStore);
  private http = inject(HttpClient);
  readonly positions = signal<Position[]>([]);
  readonly message = signal('در حال دریافت سمت‌ها…');
  readonly menu = menu;
  readonly inbox = inject(InboxService);
  private version = 0;
  private readonly router = inject(Router);
  private readonly breadcrumb = inject(BreadcrumbService);
  private updateRoute() {
    if (!this.session.hasPermissionsLoaded()) return;
    const allowed = this.menu.filter((x) => this.session.hasAnyPermission(x.name + '.Read'));
    const page = allowed.find((x) => '/' + x.path === this.router.url.split('?')[0]);
    if (!allowed.length) {
      this.message.set('این سمت دسترسی مشاهده ندارد.');
      return;
    }
    if (this.router.url.split('?')[0] === '/dashboard') {
      this.breadcrumb.setItems([]);
      this.breadcrumb.setTitle('داشبورد مدیریت ریسک');
      return;
    }
    if (!page) {
      void this.router.navigateByUrl('/dashboard');
      return;
    }
    this.breadcrumb.setTitle(page.title + ' | مدیریت ریسک');
    this.breadcrumb.setItems([{ label: page.title, routerLink: '/' + page.path }]);
  }
  constructor() {
    this.router.events.pipe(takeUntilDestroyed()).subscribe((e) => {
      if (e instanceof NavigationEnd) this.updateRoute();
    });
    inject(HttpService)
      .getAll<Position[]>(getServiceUrl() + 'RiskAccess/Positions')
      .subscribe({
        next: (rows) => {
          this.positions.set(rows);
          this.message.set(rows.length ? 'سمت فعال را انتخاب کنید.' : 'سمتی یافت نشد.');
          if (rows.length === 1) this.choose(rows[0]);
        },
        error: () => this.message.set('دریافت سمت‌ها انجام نشد. ورود و ارتباط با سامانه کاربران را بررسی کنید.'),
      });
  }
  choose(position: Position) {
    const version = ++this.version;
    this.inbox.disconnect();
    this.session.permissions.set(null);
    this.session.active.set(position);
    this.message.set('در حال بررسی دسترسی‌ها…');
    this.http.get<string[]>(getServiceUrl() + 'RiskAccess/Permissions').subscribe({
      next: (keys) => {
        if (version === this.version) {
          this.session.setPermissions(keys);
          this.inbox.connect();
          this.message.set(keys.length ? '' : 'این سمت دسترسی ندارد.');
          this.updateRoute();
        }
      },
      error: () => {
        if (version === this.version) this.message.set('بررسی دسترسی ناموفق بود.');
      },
    });
  }
}
