import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { EnvironmentalActivity } from '../../../core/models/EnvironmentalActivity';
import { EnvironmentalActivityService } from '../../../services/environmental-activity.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-environmental-activity',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './environmental-activity.html',
  styleUrls: ['./environmental-activity.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalActivityComponent extends RiskPage<EnvironmentalActivityService, EnvironmentalActivity> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(EnvironmentalActivityService), 'EnvironmentalActivity', [
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'exception', label: 'استثنا', kind: 'boolean' },
      { key: 'processType', label: 'نوع فرایند', kind: 'number' },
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
      description: [null, [Validators.required, Validators.maxLength(150)]],
      exception: [null],
      processType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
