import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { Duration } from '../../../core/models/Duration';
import { DurationService } from '../../../services/duration.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-duration',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './duration.html',
  styleUrls: ['./duration.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DurationComponent extends RiskPage<DurationService, Duration> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(DurationService), 'Duration', [
      { key: 'durationDescription', label: 'شرح مدت', kind: 'text' },
      { key: 'durationNumber', label: 'عدد مدت', kind: 'number' },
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
      durationDescription: [null, [Validators.required, Validators.maxLength(100)]],
      durationNumber: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      ventureType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
