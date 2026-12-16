import { IdentityService } from '../core/auth/identity.service';
import { menu } from './menu';
import { HeaderComponent } from './header/header';
import { SidebarComponent } from './sidebar/sidebar';
import { BreadcrumbComponent } from './breadcrumb/breadcrumb';
import { BreadcrumbService } from '../services/framework-services/breadcrumb.service';
import { Router, NavigationEnd } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Component, inject, computed, effect, untracked } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SessionStore } from '../core/auth/session.store';
@Component({
  selector: 'app-shell',
  templateUrl: './app-shell.html',
  styleUrl: './app-shell.css',
  imports: [RouterOutlet, SidebarComponent, HeaderComponent, BreadcrumbComponent],
})
export class AppShellComponent {
  private readonly identity = inject(IdentityService);
  readonly session = inject(SessionStore);
  readonly message = computed(() => {
    if (this.identity.error()) return this.identity.error();
    if (this.identity.switching()) return 'در حال بررسی دسترسی‌ها…';
    if (!this.identity.options().length) return 'سمتی یافت نشد.';
    return this.menu.some(x => this.session.hasPermission(x.name + '.Read')) ? '' : 'این سمت دسترسی مشاهده ندارد.';
  });
  readonly menu = menu;
  private readonly router = inject(Router);
  private readonly breadcrumb = inject(BreadcrumbService);
  private updateRoute() {
    if (!this.session.hasPermissionsLoaded()) return;
    const allowed = this.menu.filter((x) => this.session.hasAnyPermission(x.name + '.Read'));
    const page = allowed.find((x) => '/' + x.path === this.router.url.split('?')[0]);
    if (!allowed.length) return;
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
    effect(() => {
      if (this.session.permissions()) untracked(() => this.updateRoute());
    });
  }
}
