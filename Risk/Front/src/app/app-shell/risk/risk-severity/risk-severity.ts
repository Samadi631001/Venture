import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { RiskSeverity } from '../../../core/models/RiskSeverity';
import { RiskSeverityService } from '../../../services/risk-severity.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-risk-severity',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './risk-severity.html',
  styleUrls: ['./risk-severity.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskSeverityComponent extends RiskPage<RiskSeverityService, RiskSeverity> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(RiskSeverityService), 'RiskSeverity', [
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'abbreviation', label: 'علامت اختصاری', kind: 'text' },
      { key: 'approachId', label: 'رویکردها', kind: 'choice', source: 'Approach' },
      { key: 'isFormIdentity', label: 'فرم شناسایی', kind: 'boolean' },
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
      description: [null, [Validators.required, Validators.maxLength(50)]],
      abbreviation: [null, [Validators.required, Validators.maxLength(2)]],
      approachId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      isFormIdentity: [null],
    });
    this.form.set(formGroup);
  }
}
