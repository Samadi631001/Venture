import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { EnvironmentalMeasurement } from '../../../core/models/EnvironmentalMeasurement';
import { EnvironmentalMeasurementService } from '../../../services/environmental-measurement.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-environmental-measurement',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './environmental-measurement.html',
  styleUrls: ['./environmental-measurement.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalMeasurementComponent extends RiskPage<EnvironmentalMeasurementService, EnvironmentalMeasurement> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(EnvironmentalMeasurementService), 'EnvironmentalMeasurement', [
      { key: 'environmentalParameterId', label: 'پارامترهای ارزیابی', kind: 'choice', source: 'EnvironmentalParameter' },
      { key: 'parameterQtyFeatureEffectsId', label: 'شناسه پارامتر کمی', kind: 'number' },
      { key: 'environmentalAssessmentDetailId', label: 'جزئیات ارزیابی محیط زیست', kind: 'choice', source: 'EnvironmentalAssessmentDetail' },
      { key: 'amount', label: 'میزان', kind: 'decimal' },
      { key: 'environmentalParameterGuid', label: 'شناسه یکتای پارامتر', kind: 'text' },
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
      environmentalParameterId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      parameterQtyFeatureEffectsId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      environmentalAssessmentDetailId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      amount: [null],
      environmentalParameterGuid: [null, [Validators.maxLength(50)]],
    });
    this.form.set(formGroup);
  }
}
