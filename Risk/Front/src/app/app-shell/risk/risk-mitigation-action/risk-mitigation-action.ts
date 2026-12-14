import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskMitigationAction } from '../../../core/models/RiskMitigationAction';
import { RiskMitigationActionService } from '../../../services/risk-mitigation-action.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-risk-mitigation-action',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskMitigationActionComponent extends RiskPage<RiskMitigationActionService, RiskMitigationAction> {
  constructor() {
    super(inject(RiskMitigationActionService), 'RiskMitigationAction', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 1000},
      {"key": "riskDetailId", "label": "جزئیات ریسک", "kind": "choice", "source": "RiskDetail", "min": -2147483648, "max": 2147483647},
      {"key": "state", "label": "وضعیت", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
