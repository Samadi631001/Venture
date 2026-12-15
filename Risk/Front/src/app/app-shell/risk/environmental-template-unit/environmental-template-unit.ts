import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { EnvironmentalTemplateUnit } from '../../../core/models/EnvironmentalTemplateUnit';
import { EnvironmentalTemplateUnitService } from '../../../services/environmental-template-unit.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-environmental-template-unit',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule],
  templateUrl: './environmental-template-unit.html',
  styleUrls: ['./environmental-template-unit.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalTemplateUnitComponent extends RiskPage<EnvironmentalTemplateUnitService, EnvironmentalTemplateUnit> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(EnvironmentalTemplateUnitService), 'EnvironmentalTemplateUnit', [
      { key: 'processType', label: 'نوع فرایند', kind: 'number' },
      { key: 'unitGuid', label: 'واحد سازمانی', kind: 'unit' },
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
      processType: [null, [Validators.required, Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      unitGuid: [null, [Validators.required]],
    });
    this.form.set(formGroup);
  }
}
