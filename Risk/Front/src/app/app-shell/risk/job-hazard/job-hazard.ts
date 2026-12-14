import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { JobHazard } from '../../../core/models/JobHazard';
import { JobHazardService } from '../../../services/job-hazard.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-job-hazard',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class JobHazardComponent extends RiskPage<JobHazardService, JobHazard> {
  constructor() {
    super(inject(JobHazardService), 'JobHazard', [
      {"key": "creationDate", "label": "تاریخ ایجاد", "kind": "date", "limit": 10},
      {"key": "title", "label": "عنوان", "kind": "text", "limit": 500},
      {"key": "hazardTypeId", "label": "انواع خطر", "kind": "choice", "source": "HazardType", "min": -2147483648, "max": 2147483647},
      {"key": "formNumber", "label": "شماره فرم", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "formDate", "label": "تاریخ فرم", "kind": "date", "limit": 10},
      {"key": "processPeriodId", "label": "دوره‌های فرایند", "kind": "choice", "source": "ProcessPeriod", "min": -2147483648, "max": 2147483647},
      {"key": "processStepId", "label": "مراحل فرایند", "kind": "choice", "source": "ProcessStep", "min": -2147483648, "max": 2147483647},
      {"key": "normalType", "label": "نوع شرایط", "kind": "number", "min": -32768, "max": 32767},
      {"key": "sendType", "label": "نوع ارجاع", "kind": "number", "min": -32768, "max": 32767},
      {"key": "jobHazardPeriodId", "label": "دوره ایمنی شغلی", "kind": "choice", "source": "JobHazardPeriod", "min": -2147483648, "max": 2147483647},
      {"key": "unitGuid", "label": "واحد سازمانی", "kind": "unit"}
    ]);
  }
}
