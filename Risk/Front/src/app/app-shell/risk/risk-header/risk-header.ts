import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskHeader } from '../../../core/models/RiskHeader';
import { RiskHeaderService } from '../../../services/risk-header.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-risk-header',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskHeaderComponent extends RiskPage<RiskHeaderService, RiskHeader> {
  constructor() {
    super(inject(RiskHeaderService), 'RiskHeader', [
      {"key": "date", "label": "تاریخ", "kind": "date", "limit": 10},
      {"key": "number", "label": "شماره", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "processStepId", "label": "مراحل فرایند", "kind": "choice", "source": "ProcessStep", "min": -2147483648, "max": 2147483647},
      {"key": "processPeriodId", "label": "دوره‌های فرایند", "kind": "choice", "source": "ProcessPeriod", "min": -2147483648, "max": 2147483647},
      {"key": "riskAssessmentFormId", "label": "تعریف فرم ارزیابی", "kind": "choice", "source": "RiskAssessmentForm", "min": -2147483648, "max": 2147483647},
      {"key": "externalFormHeaderId", "label": "شناسه سربرگ خارجی", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "unitGuid", "label": "واحد سازمانی", "kind": "unit", "required": true}
    ]);
  }
}
