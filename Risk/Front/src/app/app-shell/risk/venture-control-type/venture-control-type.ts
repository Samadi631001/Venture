import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { VentureControlType } from '../../../core/models/VentureControlType';
import { VentureControlTypeService } from '../../../services/venture-control-type.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-control-type',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './venture-control-type.html',
  styleUrls: ['./venture-control-type.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureControlTypeComponent extends RiskPage<VentureControlTypeService, VentureControlType> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureControlTypeService), 'VentureControlType', [
      { key: 'controlDescription', label: 'شرح اقدام', kind: 'text' },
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
      controlDescription: [null, [Validators.required, Validators.maxLength(20)]],
    });
    this.form.set(formGroup);
  }
}
