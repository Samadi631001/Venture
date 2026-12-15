import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { VentureColumn } from '../../../core/models/VentureColumn';
import { VentureColumnService } from '../../../services/venture-column.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-column',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './venture-column.html',
  styleUrls: ['./venture-column.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureColumnComponent extends RiskPage<VentureColumnService, VentureColumn> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureColumnService), 'VentureColumn', [
      { key: 'title', label: 'عنوان', kind: 'text' },
      { key: 'formDefinitionId', label: 'تعریف فرم‌ها', kind: 'choice', source: 'FormDefinition' },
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
      title: [null, [Validators.required, Validators.maxLength(100)]],
      formDefinitionId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
