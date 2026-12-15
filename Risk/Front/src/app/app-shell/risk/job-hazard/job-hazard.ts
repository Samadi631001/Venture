import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { JobHazard } from '../../../core/models/JobHazard';
import { JobHazardService } from '../../../services/job-hazard.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-job-hazard',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './job-hazard.html',
  styleUrls: ['./job-hazard.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class JobHazardComponent extends RiskPage<JobHazardService, JobHazard> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(JobHazardService), 'JobHazard', [
      { key: 'creationDate', label: 'تاریخ ایجاد', kind: 'date' },
      { key: 'title', label: 'عنوان', kind: 'text' },
      { key: 'hazardTypeId', label: 'انواع خطر', kind: 'choice', source: 'HazardType' },
      { key: 'formNumber', label: 'شماره فرم', kind: 'number' },
      { key: 'formDate', label: 'تاریخ فرم', kind: 'date' },
      { key: 'processPeriodId', label: 'دوره‌های فرایند', kind: 'choice', source: 'ProcessPeriod' },
      { key: 'normalType', label: 'نوع شرایط', kind: 'number' },
      { key: 'jobHazardPeriodId', label: 'دوره ایمنی شغلی', kind: 'choice', source: 'JobHazardPeriod' },
      { key: 'unitGuid', label: 'واحد سازمانی', kind: 'unit' },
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
      creationDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      title: [null, [Validators.maxLength(500)]],
      hazardTypeId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      formNumber: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      formDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      processPeriodId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      normalType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      jobHazardPeriodId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      unitGuid: [null],
    });
    this.form.set(formGroup);
  }
}
