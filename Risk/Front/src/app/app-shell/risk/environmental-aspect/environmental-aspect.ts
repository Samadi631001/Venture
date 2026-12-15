import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { EnvironmentalAspect } from '../../../core/models/EnvironmentalAspect';
import { EnvironmentalAspectService } from '../../../services/environmental-aspect.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-environmental-aspect',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './environmental-aspect.html',
  styleUrls: ['./environmental-aspect.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalAspectComponent extends RiskPage<EnvironmentalAspectService, EnvironmentalAspect> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(EnvironmentalAspectService), 'EnvironmentalAspect', [
      { key: 'description', label: 'شرح', kind: 'text' },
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
      processType: [null, [Validators.required, Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
