import { IdentityService } from '../../core/auth/identity.service';
import { AuthService } from '../../core/auth/auth.service';
import { ThemeService } from '../../core/theme/theme.service';
import { RouterLink } from '@angular/router';
import { InboxService } from '../../services/inbox.service';
import { HostListener, signal } from '@angular/core';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SidebarService } from '../../services/framework-services/sidebar.service';
import { Position, SessionStore } from '../../core/auth/session.store';
@Component({
  selector: 'app-header',
  templateUrl: './header.html',
  styleUrl: './header.css',
  imports: [FormsModule, RouterLink],
})
export class HeaderComponent {
  readonly auth = inject(AuthService);
  readonly theme = inject(ThemeService);
  readonly inbox = inject(InboxService);
  readonly help = signal(false);
  @HostListener('window:keydown.f1', ['$event']) guide(e: Event) {
    e.preventDefault();
    this.help.update((v) => !v);
  }
  @HostListener('window:keydown.escape') hide() {
    this.help.set(false);
  }
  readonly sidebar = inject(SidebarService);
  readonly session = inject(SessionStore);
  private readonly identity = inject(IdentityService);
  readonly positions = this.identity.options;
  readonly switching = this.identity.switching;

  changePosition(position: Position) {
    void this.identity.switchTo(position);
  }

  readonly today = new Intl.DateTimeFormat('fa-IR', { dateStyle: 'full' }).format(new Date());
}
