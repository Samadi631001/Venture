import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskDetail } from '../../../core/models/RiskDetail';
import { RiskDetailService } from '../../../services/risk-detail.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-risk-detail',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskDetailComponent extends RiskPage<RiskDetailService, RiskDetail> {
  constructor() {
    super(inject(RiskDetailService), 'RiskDetail', [
      {"key": "riskHeaderId", "label": "فرم‌های ثبت ریسک", "kind": "choice", "source": "RiskHeader", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "description", "label": "شرح", "kind": "text", "limit": 200},
      {"key": "riskTypeId", "label": "انواع ریسک", "kind": "choice", "source": "RiskType", "min": -2147483648, "max": 2147483647},
      {"key": "consequenceId", "label": "پیامد", "kind": "choice", "source": "Consequence", "min": -2147483648, "max": 2147483647},
      {"key": "probabilityId", "label": "احتمال", "kind": "choice", "source": "Probability", "min": -2147483648, "max": 2147483647},
      {"key": "externalFormId", "label": "شناسه فرم خارجی", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "amelType", "label": "نوع عامل", "kind": "number", "min": -32768, "max": 32767},
      {"key": "approachIds", "label": "شناسه رویکردها", "kind": "text", "limit": 100}
    ]);
  }
}
