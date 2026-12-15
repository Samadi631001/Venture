import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { VenturePositiveFactor } from '../../../core/models/VenturePositiveFactor';
import { VenturePositiveFactorService } from '../../../services/venture-positive-factor.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-positive-factor',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './venture-positive-factor.html',
  styleUrls: ['./venture-positive-factor.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VenturePositiveFactorComponent extends RiskPage<VenturePositiveFactorService, VenturePositiveFactor> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VenturePositiveFactorService), 'VenturePositiveFactor', [
      { key: 'ventureId', label: 'ریسک‌های سازمانی', kind: 'choice', source: 'Venture' },
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'venturePtype', label: 'نوع عامل مثبت', kind: 'number' },
      { key: 'creationDate', label: 'تاریخ ایجاد', kind: 'date' },
      { key: 'positiveRiskTypeInsideId', label: 'نوع ریسک مثبت', kind: 'choice', source: 'InternalRiskType' },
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
      ventureId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      description: [null, [Validators.maxLength(1000)]],
      venturePtype: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      creationDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      positiveRiskTypeInsideId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
