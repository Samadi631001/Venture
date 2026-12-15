import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskAnalysisLog } from '../../../core/models/RiskAnalysisLog';
import { RiskAnalysisLogService } from '../../../services/risk-analysis-log.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-risk-analysis-log',
  standalone: true,
  imports: [RiskListComponent],
  templateUrl: './risk-analysis-log.html',
  styleUrls: ['./risk-analysis-log.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskAnalysisLogComponent extends RiskPage<RiskAnalysisLogService, RiskAnalysisLog> {

  constructor() {
    super(inject(RiskAnalysisLogService), 'RiskAnalysisLog', [
      { key: 'date', label: 'تاریخ', kind: 'date', readonly: true },
      { key: 'riskAnalysisId', label: 'تحلیل ریسک', kind: 'choice', source: 'RiskAnalysis', readonly: true },
      { key: 'riskRecordId', label: 'پرونده‌های ریسک', kind: 'choice', source: 'RiskRecord', readonly: true },
      { key: 'previousAnalysisDate', label: 'تاریخ تحلیل قبلی', kind: 'date', readonly: true },
      { key: 'consequenceBeforeId', label: 'پیامد قبلی', kind: 'choice', source: 'Consequence', readonly: true },
      { key: 'probabilityBeforeId', label: 'احتمال قبلی', kind: 'choice', source: 'Probability', readonly: true },
      { key: 'previousApproachIds', label: 'رویکردهای قبلی', kind: 'text', readonly: true },
      { key: 'processStepId', label: 'مراحل فرایند', kind: 'choice', source: 'ProcessStep', readonly: true },
      { key: 'processPeriodId', label: 'دوره‌های فرایند', kind: 'choice', source: 'ProcessPeriod', readonly: true },
      { key: 'newAnalysisDate', label: 'تاریخ تحلیل جدید', kind: 'date', readonly: true },
      { key: 'consequenceAfterId', label: 'پیامد جدید', kind: 'choice', source: 'Consequence', readonly: true },
      { key: 'newApproachIds', label: 'رویکردهای جدید', kind: 'text', readonly: true },
    ]);
  }
}
