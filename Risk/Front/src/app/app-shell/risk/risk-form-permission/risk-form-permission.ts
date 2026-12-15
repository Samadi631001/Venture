import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { RiskFormPermission } from '../../../core/models/RiskFormPermission';
import { RiskFormPermissionService } from '../../../services/risk-form-permission.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-risk-form-permission',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule],
  templateUrl: './risk-form-permission.html',
  styleUrls: ['./risk-form-permission.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskFormPermissionComponent extends RiskPage<RiskFormPermissionService, RiskFormPermission> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(RiskFormPermissionService), 'RiskFormPermission', [
      { key: 'riskAssessmentFormId', label: 'تعریف فرم ارزیابی', kind: 'choice', source: 'RiskAssessmentForm' },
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
      riskAssessmentFormId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
