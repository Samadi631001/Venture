import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { Complexity } from '../../../core/models/Complexity';
import { ComplexityService } from '../../../services/complexity.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-complexity',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './complexity.html',
  styleUrls: ['./complexity.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ComplexityComponent extends RiskPage<ComplexityService, Complexity> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(ComplexityService), 'Complexity', [
      { key: 'complexityDescription', label: 'شرح پیچیدگی', kind: 'text' },
      { key: 'complexityNumber', label: 'عدد پیچیدگی', kind: 'number' },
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
      complexityDescription: [null, [Validators.required, Validators.maxLength(100)]],
      complexityNumber: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
