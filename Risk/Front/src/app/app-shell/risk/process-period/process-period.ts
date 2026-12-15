import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { ProcessPeriod } from '../../../core/models/ProcessPeriod';
import { ProcessPeriodService } from '../../../services/process-period.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-process-period',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './process-period.html',
  styleUrls: ['./process-period.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProcessPeriodComponent extends RiskPage<ProcessPeriodService, ProcessPeriod> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(ProcessPeriodService), 'ProcessPeriod', [
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'formDefinitionId', label: 'تعریف فرم‌ها', kind: 'choice', source: 'FormDefinition' },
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
      description: [null, [Validators.required, Validators.maxLength(100)]],
      formDefinitionId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
