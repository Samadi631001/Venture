import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { RiskIdentification } from '../../../core/models/RiskIdentification';
import { RiskIdentificationService } from '../../../services/risk-identification.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-risk-identification',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './risk-identification.html',
  styleUrls: ['./risk-identification.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskIdentificationComponent extends RiskPage<RiskIdentificationService, RiskIdentification> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(RiskIdentificationService), 'RiskIdentification', [
      { key: 'riskDetailId', label: 'جزئیات ریسک', kind: 'choice', source: 'RiskDetail' },
      { key: 'riskHeaderId', label: 'فرم‌های ثبت ریسک', kind: 'choice', source: 'RiskHeader' },
      { key: 'locationType', label: 'نوع محل', kind: 'number' },
      { key: 'comment', label: 'توضیحات', kind: 'text' },
      { key: 'timeRisk', label: 'زمان وقوع', kind: 'text' },
      { key: 'identity', label: 'ماهیت', kind: 'text' },
      { key: 'date', label: 'تاریخ', kind: 'date' },
      { key: 'internalRiskTypeIds', label: 'شناسه انواع ریسک داخلی', kind: 'text' },
      { key: 'internalRiskApproachIds', label: 'شناسه رویکردهای داخلی', kind: 'text' },
      { key: 'internalRiskTypeId', label: 'انواع ریسک داخلی', kind: 'choice', source: 'InternalRiskType' },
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
      riskDetailId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      riskHeaderId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      locationType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      comment: [null, [Validators.maxLength(1000)]],
      timeRisk: [null, [Validators.maxLength(50)]],
      identity: [null, [Validators.maxLength(50)]],
      date: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      internalRiskTypeIds: [null, [Validators.maxLength(100)]],
      internalRiskApproachIds: [null, [Validators.maxLength(100)]],
      internalRiskTypeId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
