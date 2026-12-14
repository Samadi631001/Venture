import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskAnalysis } from '../../../core/models/RiskAnalysis';
import { RiskAnalysisService } from '../../../services/risk-analysis.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-risk-analysis',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskAnalysisComponent extends RiskPage<RiskAnalysisService, RiskAnalysis> {
  constructor() {
    super(inject(RiskAnalysisService), 'RiskAnalysis', [
      {"key": "date", "label": "تاریخ", "kind": "date", "limit": 10},
      {"key": "number", "label": "شماره", "kind": "text", "limit": 10},
      {"key": "riskRecordId", "label": "پرونده‌های ریسک", "kind": "choice", "source": "RiskRecord", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "consequenceId", "label": "پیامد", "kind": "choice", "source": "Consequence", "min": -2147483648, "max": 2147483647},
      {"key": "probabilityId", "label": "احتمال", "kind": "choice", "source": "Probability", "min": -2147483648, "max": 2147483647},
      {"key": "approachIds", "label": "شناسه رویکردها", "kind": "text", "limit": 100},
      {"key": "processStepId", "label": "مراحل فرایند", "kind": "choice", "source": "ProcessStep", "min": -2147483648, "max": 2147483647},
      {"key": "processPeriodId", "label": "دوره‌های فرایند", "kind": "choice", "source": "ProcessPeriod", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
