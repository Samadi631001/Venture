import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { Urgency } from '../../../core/models/Urgency';
import { UrgencyService } from '../../../services/urgency.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-urgency',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './urgency.html',
  styleUrls: ['./urgency.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UrgencyComponent extends RiskPage<UrgencyService, Urgency> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(UrgencyService), 'Urgency', [
      { key: 'urgencyDescription', label: 'شرح فوریت', kind: 'text' },
      { key: 'urgencyNumber', label: 'عدد فوریت', kind: 'number' },
      { key: 'ventureType', label: 'نوع ریسک سازمانی', kind: 'number' },
    ]);
    this.setupComponent();
    this.initializeForm();
  }

  private setupComponent(): void {
    const config = this.modalConfig();
    config.size = 'medium';
    config.modalTitle = this.info.title;
    config.submitButtonLabel = 'ذخیره';
    config.dualSave = true;
    this.modalConfig.set(config);
  }

  private initializeForm(): void {
    const formGroup = this.fb.group({
      guid: [''],
      revision: [0],
      urgencyDescription: [null, [Validators.required, Validators.maxLength(100)]],
      urgencyNumber: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      ventureType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
