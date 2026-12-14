import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { ProcessPeriod } from '../../../core/models/ProcessPeriod';
import { ProcessPeriodService } from '../../../services/process-period.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-process-period',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProcessPeriodComponent extends RiskPage<ProcessPeriodService, ProcessPeriod> {
  constructor() {
    super(inject(ProcessPeriodService), 'ProcessPeriod', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 100},
      {"key": "formDefinitionId", "label": "تعریف فرم‌ها", "kind": "choice", "source": "FormDefinition", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
