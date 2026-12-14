import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { EnvironmentalAssessment } from '../../../core/models/EnvironmentalAssessment';
import { EnvironmentalAssessmentService } from '../../../services/environmental-assessment.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-environmental-assessment',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalAssessmentComponent extends RiskPage<EnvironmentalAssessmentService, EnvironmentalAssessment> {
  constructor() {
    super(inject(EnvironmentalAssessmentService), 'EnvironmentalAssessment', [
      {"key": "date", "label": "تاریخ", "kind": "date", "limit": 10},
      {"key": "year", "label": "سال", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "processLevelId", "label": "شناسه سطح فرایند", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "processType", "label": "نوع فرایند", "kind": "number", "required": true, "min": -32768, "max": 32767},
      {"key": "sendType", "label": "نوع ارجاع", "kind": "number", "min": -32768, "max": 32767},
      {"key": "formNumber", "label": "شماره فرم", "kind": "text", "limit": 10},
      {"key": "unitGuid", "label": "واحد سازمانی", "kind": "unit"}
    ]);
  }
}
