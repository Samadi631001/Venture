import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { Intensity } from '../../../core/models/Intensity';
import { IntensityService } from '../../../services/intensity.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-intensity',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './intensity.html',
  styleUrls: ['./intensity.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class IntensityComponent extends RiskPage<IntensityService, Intensity> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(IntensityService), 'Intensity', [
      { key: 'intensityFactor', label: 'ضریب شدت', kind: 'number' },
      { key: 'intensityTitle', label: 'عنوان شدت', kind: 'text' },
      { key: 'intensityRange', label: 'بازه شدت', kind: 'text' },
      { key: 'ventureColumnId', label: 'ستون‌های ارزیابی', kind: 'choice', source: 'VentureColumn' },
      { key: 'ventureType', label: 'نوع ریسک سازمانی', kind: 'number' },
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
      intensityFactor: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      intensityTitle: [null, [Validators.maxLength(20)]],
      intensityRange: [null, [Validators.maxLength(50)]],
      ventureColumnId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      ventureType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
