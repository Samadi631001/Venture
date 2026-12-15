import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { Venture } from '../../../core/models/Venture';
import { VentureService } from '../../../services/venture.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './venture.html',
  styleUrls: ['./venture.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureComponent extends RiskPage<VentureService, Venture> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureService), 'Venture', [
      { key: 'internalRiskTypeId', label: 'انواع ریسک داخلی', kind: 'choice', source: 'InternalRiskType' },
      { key: 'formNumber', label: 'شماره فرم', kind: 'text' },
      { key: 'ventureType', label: 'نوع ریسک سازمانی', kind: 'number' },
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'ventureIdentity', label: 'ماهیت ریسک', kind: 'number' },
      { key: 'creationDate', label: 'تاریخ ایجاد', kind: 'date' },
      { key: 'dateWrite', label: 'تاریخ تنظیم', kind: 'date' },
      { key: 'processPeriodId', label: 'دوره‌های فرایند', kind: 'choice', source: 'ProcessPeriod' },
      { key: 'impactId', label: 'اثرگذاری', kind: 'choice', source: 'Impact' },
      { key: 'periodId', label: 'دوره', kind: 'choice', source: 'VenturePeriod' },
      { key: 'ventureResponseId', label: 'پاسخ به ریسک', kind: 'choice', source: 'VentureResponse' },
      { key: 'topReport', label: 'گزارش مدیریت', kind: 'number' },
      { key: 'manageChangeNo', label: 'شماره مدیریت تغییر', kind: 'text' },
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
      internalRiskTypeId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      formNumber: [null, [Validators.maxLength(10)]],
      ventureType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      description: [null, [Validators.maxLength(2000)]],
      ventureIdentity: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      creationDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      dateWrite: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      processPeriodId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      impactId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      periodId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      ventureResponseId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      topReport: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      manageChangeNo: [null, [Validators.maxLength(11)]],
      unitGuid: [null],
    });
    this.form.set(formGroup);
  }
}
