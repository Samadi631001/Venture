import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { RiskRecord } from '../../../core/models/RiskRecord';
import { RiskRecordService } from '../../../services/risk-record.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-risk-record',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './risk-record.html',
  styleUrls: ['./risk-record.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskRecordComponent extends RiskPage<RiskRecordService, RiskRecord> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(RiskRecordService), 'RiskRecord', [
      { key: 'riskAssessmentFormId', label: 'تعریف فرم ارزیابی', kind: 'choice', source: 'RiskAssessmentForm' },
      { key: 'date', label: 'تاریخ', kind: 'date' },
      { key: 'processType', label: 'نوع فرایند', kind: 'number' },
      { key: 'groupDescription', label: 'شرح گروه', kind: 'text' },
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'firstConsequence', label: 'پیامد اول', kind: 'text' },
      { key: 'secondConsequence', label: 'پیامد دوم', kind: 'text' },
      { key: 'thirdConsequence', label: 'پیامد سوم', kind: 'text' },
      { key: 'comment', label: 'توضیحات', kind: 'text' },
      { key: 'timeRisk', label: 'زمان وقوع', kind: 'number' },
      { key: 'locationType', label: 'نوع محل', kind: 'number' },
      { key: 'identity', label: 'ماهیت', kind: 'number' },
      { key: 'internalRiskTypeId', label: 'انواع ریسک داخلی', kind: 'choice', source: 'InternalRiskType' },
      { key: 'riskTypeId', label: 'انواع ریسک', kind: 'choice', source: 'RiskType' },
      { key: 'unitGuid', label: 'واحد سازمانی', kind: 'unit' },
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
      riskAssessmentFormId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      date: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      processType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      groupDescription: [null, [Validators.maxLength(200)]],
      description: [null, [Validators.maxLength(500)]],
      firstConsequence: [null, [Validators.maxLength(200)]],
      secondConsequence: [null, [Validators.maxLength(200)]],
      thirdConsequence: [null, [Validators.maxLength(200)]],
      comment: [null],
      timeRisk: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      locationType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      identity: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      internalRiskTypeId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      riskTypeId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      unitGuid: [null],
    });
    this.form.set(formGroup);
  }
}
