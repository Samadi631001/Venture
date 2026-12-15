import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { RiskControl } from '../../../core/models/RiskControl';
import { RiskControlService } from '../../../services/risk-control.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-risk-control',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './risk-control.html',
  styleUrls: ['./risk-control.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskControlComponent extends RiskPage<RiskControlService, RiskControl> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(RiskControlService), 'RiskControl', [
      { key: 'processType', label: 'نوع فرایند', kind: 'number' },
      { key: 'comment', label: 'توضیحات', kind: 'text' },
      { key: 'masterId', label: 'شناسه سند', kind: 'number' },
      { key: 'riskAnalysisId', label: 'تحلیل ریسک', kind: 'choice', source: 'RiskAnalysis' },
      { key: 'riskRecordId', label: 'پرونده‌های ریسک', kind: 'choice', source: 'RiskRecord' },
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
      processType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      comment: [null],
      masterId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      riskAnalysisId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      riskRecordId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
