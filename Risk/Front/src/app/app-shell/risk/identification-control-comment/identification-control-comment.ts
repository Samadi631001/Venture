import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { IdentificationControlComment } from '../../../core/models/IdentificationControlComment';
import { IdentificationControlCommentService } from '../../../services/identification-control-comment.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-identification-control-comment',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './identification-control-comment.html',
  styleUrls: ['./identification-control-comment.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class IdentificationControlCommentComponent extends RiskPage<IdentificationControlCommentService, IdentificationControlComment> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(IdentificationControlCommentService), 'IdentificationControlComment', [
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'riskIdentificationId', label: 'شناسایی ریسک', kind: 'choice', source: 'RiskIdentification' },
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
      description: [null, [Validators.required, Validators.maxLength(1000)]],
      riskIdentificationId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
