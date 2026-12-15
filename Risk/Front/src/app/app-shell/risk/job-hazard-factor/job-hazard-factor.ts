import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { JobHazardFactor } from '../../../core/models/JobHazardFactor';
import { JobHazardFactorService } from '../../../services/job-hazard-factor.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-job-hazard-factor',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './job-hazard-factor.html',
  styleUrls: ['./job-hazard-factor.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class JobHazardFactorComponent extends RiskPage<JobHazardFactorService, JobHazardFactor> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(JobHazardFactorService), 'JobHazardFactor', [
      { key: 'title', label: 'عنوان', kind: 'text' },
      { key: 'jobHazardId', label: 'مخاطرات شغلی', kind: 'choice', source: 'JobHazard' },
      { key: 'model', label: 'مدل', kind: 'number' },
      { key: 'creationDate', label: 'تاریخ ایجاد', kind: 'date' },
    ]);
    this.setupComponent();
    this.initializeForm();
  }

  private setupComponent(): void {
    const config = this.modalConfig();
    config.size = 'medium';
    config.modalTitle = this.info.title;
    config.submitButtonLabel = 'ذخیره';
    config.dualSave = true;
    this.modalConfig.set(config);
  }

  private initializeForm(): void {
    const formGroup = this.fb.group({
      guid: [''],
      revision: [0],
      title: [null, [Validators.required, Validators.maxLength(1000)]],
      jobHazardId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      model: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      creationDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
    });
    this.form.set(formGroup);
  }
}
