import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { ControlHeader } from '../../../core/models/ControlHeader';
import { ControlHeaderService } from '../../../services/control-header.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-control-header',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ControlHeaderComponent extends RiskPage<ControlHeaderService, ControlHeader> {
  constructor() {
    super(inject(ControlHeaderService), 'ControlHeader', [
      {"key": "date", "label": "تاریخ", "kind": "date", "limit": 10},
      {"key": "projectId", "label": "شناسه پروژه", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "processStepId", "label": "مراحل فرایند", "kind": "choice", "source": "ProcessStep", "min": -2147483648, "max": 2147483647},
      {"key": "processPeriodId", "label": "دوره‌های فرایند", "kind": "choice", "source": "ProcessPeriod", "min": -2147483648, "max": 2147483647},
      {"key": "number", "label": "شماره", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "riskDetailId", "label": "جزئیات ریسک", "kind": "choice", "source": "RiskDetail", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "riskHeaderId", "label": "فرم‌های ثبت ریسک", "kind": "choice", "source": "RiskHeader", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
