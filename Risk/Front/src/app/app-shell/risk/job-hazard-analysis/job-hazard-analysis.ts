import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { JobHazardAnalysis } from '../../../core/models/JobHazardAnalysis';
import { JobHazardAnalysisService } from '../../../services/job-hazard-analysis.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-job-hazard-analysis',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class JobHazardAnalysisComponent extends RiskPage<JobHazardAnalysisService, JobHazardAnalysis> {
  constructor() {
    super(inject(JobHazardAnalysisService), 'JobHazardAnalysis', [
      {"key": "jobHazardId", "label": "مخاطرات شغلی", "kind": "choice", "source": "JobHazard", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "ventureProbabilityId", "label": "احتمال ریسک سازمانی", "kind": "choice", "source": "VentureProbability", "min": -2147483648, "max": 2147483647},
      {"key": "intensityId", "label": "شدت", "kind": "choice", "source": "Intensity", "min": -2147483648, "max": 2147483647},
      {"key": "creationDate", "label": "تاریخ ایجاد", "kind": "date", "limit": 10},
      {"key": "jobHazardPeriodId", "label": "دوره ایمنی شغلی", "kind": "choice", "source": "JobHazardPeriod", "min": -2147483648, "max": 2147483647},
      {"key": "sendType", "label": "نوع ارجاع", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
