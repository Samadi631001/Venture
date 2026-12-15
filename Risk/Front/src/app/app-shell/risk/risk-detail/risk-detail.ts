import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { RiskDetail } from '../../../core/models/RiskDetail';
import { RiskDetailService } from '../../../services/risk-detail.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-risk-detail',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './risk-detail.html',
  styleUrls: ['./risk-detail.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskDetailComponent extends RiskPage<RiskDetailService, RiskDetail> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(RiskDetailService), 'RiskDetail', [
      { key: 'riskHeaderId', label: 'فرم‌های ثبت ریسک', kind: 'choice', source: 'RiskHeader' },
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'riskTypeId', label: 'انواع ریسک', kind: 'choice', source: 'RiskType' },
      { key: 'consequenceId', label: 'پیامد', kind: 'choice', source: 'Consequence' },
      { key: 'probabilityId', label: 'احتمال', kind: 'choice', source: 'Probability' },
      { key: 'externalFormId', label: 'شناسه فرم خارجی', kind: 'number' },
      { key: 'amelType', label: 'نوع عامل', kind: 'number' },
      { key: 'approachIds', label: 'شناسه رویکردها', kind: 'text' },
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
      riskHeaderId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      description: [null, [Validators.maxLength(200)]],
      riskTypeId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      consequenceId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      probabilityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      externalFormId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      amelType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      approachIds: [null, [Validators.maxLength(100)]],
    });
    this.form.set(formGroup);
  }
}
