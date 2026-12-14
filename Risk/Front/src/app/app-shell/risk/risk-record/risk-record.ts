import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskRecord } from '../../../core/models/RiskRecord';
import { RiskRecordService } from '../../../services/risk-record.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-risk-record',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskRecordComponent extends RiskPage<RiskRecordService, RiskRecord> {
  constructor() {
    super(inject(RiskRecordService), 'RiskRecord', [
      {"key": "riskAssessmentFormId", "label": "تعریف فرم ارزیابی", "kind": "choice", "source": "RiskAssessmentForm", "min": -2147483648, "max": 2147483647},
      {"key": "date", "label": "تاریخ", "kind": "date", "limit": 10},
      {"key": "processType", "label": "نوع فرایند", "kind": "number", "min": -32768, "max": 32767},
      {"key": "groupDescription", "label": "شرح گروه", "kind": "text", "limit": 200},
      {"key": "description", "label": "شرح", "kind": "text", "limit": 500},
      {"key": "firstConsequence", "label": "پیامد اول", "kind": "text", "limit": 200},
      {"key": "secondConsequence", "label": "پیامد دوم", "kind": "text", "limit": 200},
      {"key": "thirdConsequence", "label": "پیامد سوم", "kind": "text", "limit": 200},
      {"key": "comment", "label": "توضیحات", "kind": "text"},
      {"key": "timeRisk", "label": "زمان وقوع", "kind": "number", "min": -32768, "max": 32767},
      {"key": "locationType", "label": "نوع محل", "kind": "number", "min": -32768, "max": 32767},
      {"key": "identity", "label": "ماهیت", "kind": "number", "min": -32768, "max": 32767},
      {"key": "internalRiskTypeId", "label": "انواع ریسک داخلی", "kind": "choice", "source": "InternalRiskType", "min": -2147483648, "max": 2147483647},
      {"key": "riskTypeId", "label": "انواع ریسک", "kind": "choice", "source": "RiskType", "min": -2147483648, "max": 2147483647},
      {"key": "unitGuid", "label": "واحد سازمانی", "kind": "unit"}
    ]);
  }
}
