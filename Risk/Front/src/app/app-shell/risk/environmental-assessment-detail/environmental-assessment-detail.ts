import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { EnvironmentalAssessmentDetail } from '../../../core/models/EnvironmentalAssessmentDetail';
import { EnvironmentalAssessmentDetailService } from '../../../services/environmental-assessment-detail.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-environmental-assessment-detail',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalAssessmentDetailComponent extends RiskPage<EnvironmentalAssessmentDetailService, EnvironmentalAssessmentDetail> {
  constructor() {
    super(inject(EnvironmentalAssessmentDetailService), 'EnvironmentalAssessmentDetail', [
      {"key": "environmentalAssessmentId", "label": "ارزیابی زیست‌محیطی", "kind": "choice", "source": "EnvironmentalAssessment", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "environmentalActivityId", "label": "فعالیت‌های زیست‌محیطی", "kind": "choice", "source": "EnvironmentalActivity", "min": -2147483648, "max": 2147483647},
      {"key": "physicalScore", "label": "امتیاز فیزیکی", "kind": "decimal"},
      {"key": "physicalId", "label": "شناسه فیزیکی", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "dischargeScore", "label": "امتیاز انتشار", "kind": "decimal"},
      {"key": "dischargeId", "label": "شناسه انتشار", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "toxicityScore", "label": "امتیاز سمیت", "kind": "decimal"},
      {"key": "toxicityId", "label": "شناسه سمیت", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "controlScore", "label": "امتیاز کنترل", "kind": "decimal"},
      {"key": "controlId", "label": "شناسه کنترل", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "degreeScore", "label": "امتیاز درجه", "kind": "decimal"},
      {"key": "degreeId", "label": "شناسه درجه", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "sensitivityScore", "label": "امتیاز حساسیت", "kind": "decimal"},
      {"key": "sensitivityId", "label": "شناسه حساسیت", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "lifeCycleScore", "label": "امتیاز چرخه عمر", "kind": "decimal"},
      {"key": "lifeCycleId", "label": "شناسه چرخه عمر", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "legalRequirementScore", "label": "امتیاز الزام قانونی", "kind": "decimal"},
      {"key": "legalRequirementId", "label": "شناسه الزام قانونی", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "resourceWasteScore", "label": "امتیاز اتلاف منابع", "kind": "decimal"},
      {"key": "resourceWasteId", "label": "شناسه اتلاف منابع", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "quantity", "label": "مقدار", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "probabilityScore", "label": "امتیاز احتمال", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "probabilityId", "label": "شناسه احتمال", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "detectionScore", "label": "امتیاز تشخیص", "kind": "decimal"},
      {"key": "detectabilityId", "label": "شناسه تشخیص‌پذیری", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "controlCoefficient", "label": "ضریب کنترل", "kind": "decimal"},
      {"key": "coefficientId", "label": "شناسه ضریب", "kind": "number", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "actions", "label": "اقدامات", "kind": "text"},
      {"key": "isNormal", "label": "عادی", "kind": "boolean"},
      {"key": "isAbnormal", "label": "غیرعادی", "kind": "boolean"},
      {"key": "isEmergency", "label": "اضطراری", "kind": "boolean"},
      {"key": "dangerType", "label": "نوع خطر", "kind": "text", "limit": 50}
    ]);
  }
}
