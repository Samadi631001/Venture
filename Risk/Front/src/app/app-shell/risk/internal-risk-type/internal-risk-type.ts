import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { InternalRiskType } from '../../../core/models/InternalRiskType';
import { InternalRiskTypeService } from '../../../services/internal-risk-type.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-internal-risk-type',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './internal-risk-type.html',
  styleUrls: ['./internal-risk-type.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class InternalRiskTypeComponent extends RiskPage<InternalRiskTypeService, InternalRiskType> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(InternalRiskTypeService), 'InternalRiskType', [
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'type', label: 'نوع', kind: 'number' },
      { key: 'riskGroupName', label: 'نام گروه ریسک', kind: 'text' },
      { key: 'comment1', label: 'توضیحات اول', kind: 'text' },
      { key: 'comment2', label: 'توضیحات دوم', kind: 'text' },
    ]);
    this.setupComponent();
    this.initializeForm();
  }

  private setupComponent(): void {
    const config = this.modalConfig();
    config.size = 'large';
    config.modalTitle = this.info.title;
    config.submitButtonLabel = 'ذخیره';
    config.dualSave = true;
    this.modalConfig.set(config);
  }

  private initializeForm(): void {
    const formGroup = this.fb.group({
      guid: [''],
      revision: [0],
      description: [null, [Validators.maxLength(50)]],
      type: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      riskGroupName: [null, [Validators.maxLength(40)]],
      comment1: [null, [Validators.maxLength(1000)]],
      comment2: [null, [Validators.maxLength(1000)]],
    });
    this.form.set(formGroup);
  }
}
