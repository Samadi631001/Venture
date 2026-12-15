import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { JobHazardAnalysis } from '../../../core/models/JobHazardAnalysis';
import { JobHazardAnalysisService } from '../../../services/job-hazard-analysis.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-job-hazard-analysis',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule],
  templateUrl: './job-hazard-analysis.html',
  styleUrls: ['./job-hazard-analysis.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class JobHazardAnalysisComponent extends RiskPage<JobHazardAnalysisService, JobHazardAnalysis> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(JobHazardAnalysisService), 'JobHazardAnalysis', [
      { key: 'jobHazardId', label: 'مخاطرات شغلی', kind: 'choice', source: 'JobHazard' },
      { key: 'ventureProbabilityId', label: 'احتمال ریسک سازمانی', kind: 'choice', source: 'VentureProbability' },
      { key: 'intensityId', label: 'شدت', kind: 'choice', source: 'Intensity' },
      { key: 'creationDate', label: 'تاریخ ایجاد', kind: 'date' },
      { key: 'jobHazardPeriodId', label: 'دوره ایمنی شغلی', kind: 'choice', source: 'JobHazardPeriod' },
      { key: 'sendType', label: 'نوع ارجاع', kind: 'number' },
    ]);
    this.setupComponent();
    this.initializeForm();
  }

  private setupComponent(): void {
    const config = this.modalConfig();
    config.size = 'large';
    config.modalTitle = this.info.title;
    config.submitButtonLabel = 'ذخیره';
    config.dualSave = true;
    this.modalConfig.set(config);
  }

  private initializeForm(): void {
    const formGroup = this.fb.group({
      guid: [''],
      revision: [0],
      jobHazardId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      ventureProbabilityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      intensityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      creationDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      jobHazardPeriodId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      sendType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
