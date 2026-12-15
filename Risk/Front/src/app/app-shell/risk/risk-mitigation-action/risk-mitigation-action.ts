import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { RiskMitigationAction } from '../../../core/models/RiskMitigationAction';
import { RiskMitigationActionService } from '../../../services/risk-mitigation-action.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-risk-mitigation-action',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './risk-mitigation-action.html',
  styleUrls: ['./risk-mitigation-action.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskMitigationActionComponent extends RiskPage<RiskMitigationActionService, RiskMitigationAction> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(RiskMitigationActionService), 'RiskMitigationAction', [
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'riskDetailId', label: 'جزئیات ریسک', kind: 'choice', source: 'RiskDetail' },
      { key: 'state', label: 'وضعیت', kind: 'number' },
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
      description: [null, [Validators.required, Validators.maxLength(1000)]],
      riskDetailId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      state: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
