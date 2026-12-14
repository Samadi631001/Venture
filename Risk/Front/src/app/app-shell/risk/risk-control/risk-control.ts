import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskControl } from '../../../core/models/RiskControl';
import { RiskControlService } from '../../../services/risk-control.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-risk-control',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskControlComponent extends RiskPage<RiskControlService, RiskControl> {
  constructor() {
    super(inject(RiskControlService), 'RiskControl', [
      {"key": "processType", "label": "نوع فرایند", "kind": "number", "min": -32768, "max": 32767},
      {"key": "comment", "label": "توضیحات", "kind": "text"},
      {"key": "masterId", "label": "شناسه سند", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "riskAnalysisId", "label": "تحلیل ریسک", "kind": "choice", "source": "RiskAnalysis", "min": -2147483648, "max": 2147483647},
      {"key": "riskRecordId", "label": "پرونده‌های ریسک", "kind": "choice", "source": "RiskRecord", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
