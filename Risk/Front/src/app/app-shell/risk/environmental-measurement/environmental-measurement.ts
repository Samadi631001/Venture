import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { EnvironmentalMeasurement } from '../../../core/models/EnvironmentalMeasurement';
import { EnvironmentalMeasurementService } from '../../../services/environmental-measurement.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-environmental-measurement',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalMeasurementComponent extends RiskPage<EnvironmentalMeasurementService, EnvironmentalMeasurement> {
  constructor() {
    super(inject(EnvironmentalMeasurementService), 'EnvironmentalMeasurement', [
      {"key": "environmentalParameterId", "label": "پارامترهای ارزیابی", "kind": "choice", "source": "EnvironmentalParameter", "min": -2147483648, "max": 2147483647},
      {"key": "parameterQtyFeatureEffectsId", "label": "شناسه پارامتر کمی", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "environmentalAssessmentDetailId", "label": "جزئیات ارزیابی محیط زیست", "kind": "choice", "source": "EnvironmentalAssessmentDetail", "min": -2147483648, "max": 2147483647},
      {"key": "amount", "label": "میزان", "kind": "decimal"},
      {"key": "environmentalParameterGuid", "label": "شناسه یکتای پارامتر", "kind": "text", "limit": 50}
    ]);
  }
}
