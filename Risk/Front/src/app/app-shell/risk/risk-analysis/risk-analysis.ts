import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { RiskAnalysis } from '../../../core/models/RiskAnalysis';
import { RiskAnalysisService } from '../../../services/risk-analysis.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-risk-analysis',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './risk-analysis.html',
  styleUrls: ['./risk-analysis.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskAnalysisComponent extends RiskPage<RiskAnalysisService, RiskAnalysis> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(RiskAnalysisService), 'RiskAnalysis', [
      { key: 'date', label: 'تاریخ', kind: 'date' },
      { key: 'number', label: 'شماره', kind: 'text' },
      { key: 'riskRecordId', label: 'پرونده‌های ریسک', kind: 'choice', source: 'RiskRecord' },
      { key: 'consequenceId', label: 'پیامد', kind: 'choice', source: 'Consequence' },
      { key: 'probabilityId', label: 'احتمال', kind: 'choice', source: 'Probability' },
      { key: 'approachIds', label: 'شناسه رویکردها', kind: 'text' },
      { key: 'processStepId', label: 'مراحل فرایند', kind: 'choice', source: 'ProcessStep' },
      { key: 'processPeriodId', label: 'دوره‌های فرایند', kind: 'choice', source: 'ProcessPeriod' },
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
      date: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      number: [null, [Validators.maxLength(10)]],
      riskRecordId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      consequenceId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      probabilityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      approachIds: [null, [Validators.maxLength(100)]],
      processStepId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      processPeriodId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
