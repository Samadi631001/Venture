import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { VentureResponse } from '../../../core/models/VentureResponse';
import { VentureResponseService } from '../../../services/venture-response.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-response',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './venture-response.html',
  styleUrls: ['./venture-response.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureResponseComponent extends RiskPage<VentureResponseService, VentureResponse> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureResponseService), 'VentureResponse', [
      { key: 'responseDescription', label: 'شرح پاسخ', kind: 'text' },
      { key: 'responseType', label: 'نوع پاسخ', kind: 'number' },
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
      responseDescription: [null, [Validators.required, Validators.maxLength(50)]],
      responseType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
