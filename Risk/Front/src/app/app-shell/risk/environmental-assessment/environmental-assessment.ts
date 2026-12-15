import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { EnvironmentalAssessment } from '../../../core/models/EnvironmentalAssessment';
import { EnvironmentalAssessmentService } from '../../../services/environmental-assessment.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-environmental-assessment',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './environmental-assessment.html',
  styleUrls: ['./environmental-assessment.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalAssessmentComponent extends RiskPage<EnvironmentalAssessmentService, EnvironmentalAssessment> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(EnvironmentalAssessmentService), 'EnvironmentalAssessment', [
      { key: 'date', label: 'تاریخ', kind: 'date' },
      { key: 'year', label: 'سال', kind: 'number' },
      { key: 'processType', label: 'نوع فرایند', kind: 'number' },
      { key: 'formNumber', label: 'شماره فرم', kind: 'text' },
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
      date: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      year: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      processType: [null, [Validators.required, Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      formNumber: [null, [Validators.maxLength(10)]],
      unitGuid: [null],
    });
    this.form.set(formGroup);
  }
}
