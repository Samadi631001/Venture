import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { FormDefinition } from '../../../core/models/FormDefinition';
import { FormDefinitionService } from '../../../services/form-definition.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-form-definition',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './form-definition.html',
  styleUrls: ['./form-definition.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class FormDefinitionComponent extends RiskPage<FormDefinitionService, FormDefinition> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(FormDefinitionService), 'FormDefinition', [
      { key: 'description', label: 'شرح', kind: 'text' },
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
      description: [null, [Validators.required, Validators.maxLength(100)]],
    });
    this.form.set(formGroup);
  }
}
