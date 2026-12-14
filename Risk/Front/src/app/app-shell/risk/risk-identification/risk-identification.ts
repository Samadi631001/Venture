import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskIdentification } from '../../../core/models/RiskIdentification';
import { RiskIdentificationService } from '../../../services/risk-identification.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-risk-identification',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskIdentificationComponent extends RiskPage<RiskIdentificationService, RiskIdentification> {
  constructor() {
    super(inject(RiskIdentificationService), 'RiskIdentification', [
      {"key": "riskDetailId", "label": "جزئیات ریسک", "kind": "choice", "source": "RiskDetail", "min": -2147483648, "max": 2147483647},
      {"key": "riskHeaderId", "label": "فرم‌های ثبت ریسک", "kind": "choice", "source": "RiskHeader", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "locationType", "label": "نوع محل", "kind": "number", "min": -32768, "max": 32767},
      {"key": "comment", "label": "توضیحات", "kind": "text", "limit": 1000},
      {"key": "timeRisk", "label": "زمان وقوع", "kind": "text", "limit": 50},
      {"key": "identity", "label": "ماهیت", "kind": "text", "limit": 50},
      {"key": "date", "label": "تاریخ", "kind": "date", "limit": 10},
      {"key": "internalRiskTypeIds", "label": "شناسه انواع ریسک داخلی", "kind": "text", "limit": 100},
      {"key": "internalRiskApproachIds", "label": "شناسه رویکردهای داخلی", "kind": "text", "limit": 100},
      {"key": "internalRiskTypeId", "label": "انواع ریسک داخلی", "kind": "choice", "source": "InternalRiskType", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
