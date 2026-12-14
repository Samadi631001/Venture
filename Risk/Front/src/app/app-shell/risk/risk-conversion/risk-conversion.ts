import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskConversion } from '../../../core/models/RiskConversion';
import { RiskConversionService } from '../../../services/risk-conversion.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-risk-conversion',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskConversionComponent extends RiskPage<RiskConversionService, RiskConversion> {
  constructor() {
    super(inject(RiskConversionService), 'RiskConversion', [
      {"key": "type", "label": "نوع", "kind": "text", "limit": 300},
      {"key": "description", "label": "شرح", "kind": "text"},
      {"key": "probability", "label": "احتمال", "kind": "text", "limit": 2},
      {"key": "consequence", "label": "پیامد", "kind": "text", "limit": 10},
      {"key": "mitigationActions", "label": "اقدامات کاهش ریسک", "kind": "text", "limit": 1000},
      {"key": "riskHeaderId", "label": "فرم‌های ثبت ریسک", "kind": "choice", "source": "RiskHeader", "min": -2147483648, "max": 2147483647},
      {"key": "comment", "label": "توضیحات", "kind": "text"},
      {"key": "priorMitigationActions", "label": "اقدامات قبلی", "kind": "text"}
    ]);
  }
}
