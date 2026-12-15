import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { ProcessStep } from '../../../core/models/ProcessStep';
import { ProcessStepService } from '../../../services/process-step.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-process-step',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './process-step.html',
  styleUrls: ['./process-step.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProcessStepComponent extends RiskPage<ProcessStepService, ProcessStep> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(ProcessStepService), 'ProcessStep', [
      { key: 'firstDescription', label: 'شرح اول', kind: 'text' },
      { key: 'secondDescription', label: 'شرح دوم', kind: 'text' },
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
      firstDescription: [null, [Validators.required, Validators.maxLength(50)]],
      secondDescription: [null, [Validators.maxLength(100)]],
    });
    this.form.set(formGroup);
  }
}
