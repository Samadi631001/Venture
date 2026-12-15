import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { ControlHeader } from '../../../core/models/ControlHeader';
import { ControlHeaderService } from '../../../services/control-header.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-control-header',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule],
  templateUrl: './control-header.html',
  styleUrls: ['./control-header.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ControlHeaderComponent extends RiskPage<ControlHeaderService, ControlHeader> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(ControlHeaderService), 'ControlHeader', [
      { key: 'date', label: 'تاریخ', kind: 'date' },
      { key: 'projectId', label: 'شناسه پروژه', kind: 'number' },
      { key: 'processPeriodId', label: 'دوره‌های فرایند', kind: 'choice', source: 'ProcessPeriod' },
      { key: 'number', label: 'شماره', kind: 'number' },
      { key: 'riskDetailId', label: 'جزئیات ریسک', kind: 'choice', source: 'RiskDetail' },
      { key: 'riskHeaderId', label: 'فرم‌های ثبت ریسک', kind: 'choice', source: 'RiskHeader' },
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
      projectId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      processPeriodId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      number: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      riskDetailId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      riskHeaderId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
