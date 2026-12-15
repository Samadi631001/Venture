import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { HazardType } from '../../../core/models/HazardType';
import { HazardTypeService } from '../../../services/hazard-type.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-hazard-type',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './hazard-type.html',
  styleUrls: ['./hazard-type.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class HazardTypeComponent extends RiskPage<HazardTypeService, HazardType> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(HazardTypeService), 'HazardType', [
      { key: 'title', label: 'عنوان', kind: 'text' },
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
      title: [null, [Validators.required, Validators.maxLength(50)]],
    });
    this.form.set(formGroup);
  }
}
