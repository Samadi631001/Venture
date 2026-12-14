import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskAssessmentForm } from '../../../core/models/RiskAssessmentForm';
import { RiskAssessmentFormService } from '../../../services/risk-assessment-form.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-risk-assessment-form',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskAssessmentFormComponent extends RiskPage<RiskAssessmentFormService, RiskAssessmentForm> {
  constructor() {
    super(inject(RiskAssessmentFormService), 'RiskAssessmentForm', [
      {"key": "name", "label": "نام", "kind": "text", "required": true, "limit": 100}
    ]);
  }
}
