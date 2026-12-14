import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { JobHazardFactor } from '../../../core/models/JobHazardFactor';
import { JobHazardFactorService } from '../../../services/job-hazard-factor.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-job-hazard-factor',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class JobHazardFactorComponent extends RiskPage<JobHazardFactorService, JobHazardFactor> {
  constructor() {
    super(inject(JobHazardFactorService), 'JobHazardFactor', [
      {"key": "title", "label": "عنوان", "kind": "text", "required": true, "limit": 1000},
      {"key": "jobHazardId", "label": "مخاطرات شغلی", "kind": "choice", "source": "JobHazard", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "model", "label": "مدل", "kind": "number", "min": -32768, "max": 32767},
      {"key": "creationDate", "label": "تاریخ ایجاد", "kind": "date", "limit": 10}
    ]);
  }
}
