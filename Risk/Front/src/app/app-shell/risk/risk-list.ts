import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ServiceBase } from '../../services/framework-services/service.base';
import { LabelButtonComponent } from '../../shared/custom-buttons/label-button';
import { IconButtonComponent } from '../../shared/custom-buttons/icon-button';
import { WorkflowActionComponent } from './workflow/workflow-action';
import type { RiskPage, Row } from './risk-page';

@Component({
  selector: 'app-risk-list',
  standalone: true,
  imports: [FormsModule, RouterLink, LabelButtonComponent, IconButtonComponent, WorkflowActionComponent],
  templateUrl: './risk-list.html',
  styleUrls: ['./risk-list.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RiskListComponent<S extends ServiceBase, R extends Row> {
  readonly page = input.required<RiskPage<S, R>>();
}
