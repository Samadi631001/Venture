import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { VentureRelation } from '../../../core/models/VentureRelation';
import { VentureRelationService } from '../../../services/venture-relation.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-relation',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './venture-relation.html',
  styleUrls: ['./venture-relation.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureRelationComponent extends RiskPage<VentureRelationService, VentureRelation> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureRelationService), 'VentureRelation', [
      { key: 'relationName', label: 'عنوان رابطه', kind: 'text' },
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
      relationName: [null, [Validators.required, Validators.maxLength(50)]],
      unitGuid: [null],
    });
    this.form.set(formGroup);
  }
}
