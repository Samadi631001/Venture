import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskSeverity } from '../../../core/models/RiskSeverity';
import { RiskSeverityService } from '../../../services/risk-severity.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-risk-severity',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskSeverityComponent extends RiskPage<RiskSeverityService, RiskSeverity> {
  constructor() {
    super(inject(RiskSeverityService), 'RiskSeverity', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 50},
      {"key": "abbreviation", "label": "علامت اختصاری", "kind": "text", "required": true, "limit": 2},
      {"key": "approachId", "label": "رویکردها", "kind": "choice", "source": "Approach", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "isFormIdentity", "label": "فرم شناسایی", "kind": "boolean"}
    ]);
  }
}
