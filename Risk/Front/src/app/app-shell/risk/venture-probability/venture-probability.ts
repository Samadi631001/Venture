import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { VentureProbability } from '../../../core/models/VentureProbability';
import { VentureProbabilityService } from '../../../services/venture-probability.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-probability',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './venture-probability.html',
  styleUrls: ['./venture-probability.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureProbabilityComponent extends RiskPage<VentureProbabilityService, VentureProbability> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureProbabilityService), 'VentureProbability', [
      { key: 'probabilityDescription', label: 'شرح احتمال', kind: 'text' },
      { key: 'probabilityNumber', label: 'عدد احتمال', kind: 'number' },
      { key: 'ventureColumnId', label: 'ستون‌های ارزیابی', kind: 'choice', source: 'VentureColumn' },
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
      probabilityDescription: [null, [Validators.required, Validators.maxLength(100)]],
      probabilityNumber: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      ventureColumnId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      ventureType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
