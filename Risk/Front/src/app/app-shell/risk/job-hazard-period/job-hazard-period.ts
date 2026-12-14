import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { JobHazardPeriod } from '../../../core/models/JobHazardPeriod';
import { JobHazardPeriodService } from '../../../services/job-hazard-period.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-job-hazard-period',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class JobHazardPeriodComponent extends RiskPage<JobHazardPeriodService, JobHazardPeriod> {
  constructor() {
    super(inject(JobHazardPeriodService), 'JobHazardPeriod', [
      {"key": "startDate", "label": "تاریخ شروع", "kind": "date", "limit": 10},
      {"key": "endDate", "label": "تاریخ پایان", "kind": "date", "limit": 10},
      {"key": "closePeriod", "label": "بسته بودن دوره", "kind": "boolean"},
      {"key": "periodDescription", "label": "شرح دوره", "kind": "text", "limit": 100},
      {"key": "isVisible", "label": "نمایش", "kind": "boolean"},
      {"key": "jobHazardPeriodId", "label": "دوره ایمنی شغلی", "kind": "number", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
