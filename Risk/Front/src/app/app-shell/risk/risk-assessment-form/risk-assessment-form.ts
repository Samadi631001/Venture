import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { RiskAssessmentForm } from '../../../core/models/RiskAssessmentForm';
import { RiskAssessmentFormService } from '../../../services/risk-assessment-form.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-risk-assessment-form',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './risk-assessment-form.html',
  styleUrls: ['./risk-assessment-form.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskAssessmentFormComponent extends RiskPage<RiskAssessmentFormService, RiskAssessmentForm> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(RiskAssessmentFormService), 'RiskAssessmentForm', [
      { key: 'name', label: 'نام', kind: 'text' },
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
      name: [null, [Validators.required, Validators.maxLength(100)]],
    });
    this.form.set(formGroup);
  }
}
