import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { ProcessStep } from '../../../core/models/ProcessStep';
import { ProcessStepService } from '../../../services/process-step.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-process-step',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProcessStepComponent extends RiskPage<ProcessStepService, ProcessStep> {
  constructor() {
    super(inject(ProcessStepService), 'ProcessStep', [
      {"key": "firstDescription", "label": "شرح اول", "kind": "text", "required": true, "limit": 50},
      {"key": "secondDescription", "label": "شرح دوم", "kind": "text", "limit": 100}
    ]);
  }
}
