import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskFormPermission } from '../../../core/models/RiskFormPermission';
import { RiskFormPermissionService } from '../../../services/risk-form-permission.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-risk-form-permission',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskFormPermissionComponent extends RiskPage<RiskFormPermissionService, RiskFormPermission> {
  constructor() {
    super(inject(RiskFormPermissionService), 'RiskFormPermission', [
      {"key": "riskAssessmentFormId", "label": "تعریف فرم ارزیابی", "kind": "choice", "source": "RiskAssessmentForm", "required": true, "min": -2147483648, "max": 2147483647}
    ]);
  }
}
