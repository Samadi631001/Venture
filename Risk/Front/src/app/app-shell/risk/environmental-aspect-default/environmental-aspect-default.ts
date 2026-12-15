import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { EnvironmentalAspectDefault } from '../../../core/models/EnvironmentalAspectDefault';
import { EnvironmentalAspectDefaultService } from '../../../services/environmental-aspect-default.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-environmental-aspect-default',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './environmental-aspect-default.html',
  styleUrls: ['./environmental-aspect-default.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalAspectDefaultComponent extends RiskPage<EnvironmentalAspectDefaultService, EnvironmentalAspectDefault> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(EnvironmentalAspectDefaultService), 'EnvironmentalAspectDefault', [
      { key: 'value', label: 'مقدار', kind: 'decimal' },
      { key: 'startDate', label: 'سال شروع', kind: 'text' },
      { key: 'endDate', label: 'سال پایان', kind: 'text' },
      { key: 'series', label: 'سری', kind: 'text' },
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
      value: [null],
      startDate: [null, [Validators.maxLength(4)]],
      endDate: [null, [Validators.maxLength(4)]],
      series: [null, [Validators.maxLength(100)]],
    });
    this.form.set(formGroup);
  }
}
