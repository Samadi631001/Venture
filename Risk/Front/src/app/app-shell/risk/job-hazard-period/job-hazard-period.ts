import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { JobHazardPeriod } from '../../../core/models/JobHazardPeriod';
import { JobHazardPeriodService } from '../../../services/job-hazard-period.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-job-hazard-period',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './job-hazard-period.html',
  styleUrls: ['./job-hazard-period.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class JobHazardPeriodComponent extends RiskPage<JobHazardPeriodService, JobHazardPeriod> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(JobHazardPeriodService), 'JobHazardPeriod', [
      { key: 'startDate', label: 'تاریخ شروع', kind: 'date' },
      { key: 'endDate', label: 'تاریخ پایان', kind: 'date' },
      { key: 'closePeriod', label: 'بسته بودن دوره', kind: 'boolean' },
      { key: 'periodDescription', label: 'شرح دوره', kind: 'text' },
      { key: 'isVisible', label: 'نمایش', kind: 'boolean' },
      { key: 'jobHazardPeriodId', label: 'دوره ایمنی شغلی', kind: 'number' },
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
      startDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      endDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      closePeriod: [null],
      periodDescription: [null, [Validators.maxLength(100)]],
      isVisible: [null],
      jobHazardPeriodId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
