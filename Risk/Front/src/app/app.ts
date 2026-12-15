import { inject } from '@angular/core';
import { SessionBootstrapService } from './core/auth/session-bootstrap.service';
import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { LoadingBarComponent } from './core/loading/loading-bar.component';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, LoadingBarComponent],
  templateUrl: './app.html',
  styleUrl: './app.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  readonly session = inject(SessionBootstrapService);
  retry() { window.location.reload(); }
}
