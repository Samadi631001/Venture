import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { RiskConversion } from '../../../core/models/RiskConversion';
import { RiskConversionService } from '../../../services/risk-conversion.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-risk-conversion',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './risk-conversion.html',
  styleUrls: ['./risk-conversion.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskConversionComponent extends RiskPage<RiskConversionService, RiskConversion> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(RiskConversionService), 'RiskConversion', [
      { key: 'type', label: 'نوع', kind: 'text' },
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'probability', label: 'احتمال', kind: 'text' },
      { key: 'consequence', label: 'پیامد', kind: 'text' },
      { key: 'mitigationActions', label: 'اقدامات کاهش ریسک', kind: 'text' },
      { key: 'riskHeaderId', label: 'فرم‌های ثبت ریسک', kind: 'choice', source: 'RiskHeader' },
      { key: 'comment', label: 'توضیحات', kind: 'text' },
      { key: 'priorMitigationActions', label: 'اقدامات قبلی', kind: 'text' },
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
      type: [null, [Validators.maxLength(300)]],
      description: [null],
      probability: [null, [Validators.maxLength(2)]],
      consequence: [null, [Validators.maxLength(10)]],
      mitigationActions: [null, [Validators.maxLength(1000)]],
      riskHeaderId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      comment: [null],
      priorMitigationActions: [null],
    });
    this.form.set(formGroup);
  }
}
