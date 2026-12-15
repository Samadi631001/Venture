import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { VentureControlStatus } from '../../../core/models/VentureControlStatus';
import { VentureControlStatusService } from '../../../services/venture-control-status.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-control-status',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './venture-control-status.html',
  styleUrls: ['./venture-control-status.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureControlStatusComponent extends RiskPage<VentureControlStatusService, VentureControlStatus> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureControlStatusService), 'VentureControlStatus', [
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
      description: [null, [Validators.required, Validators.maxLength(50)]],
    });
    this.form.set(formGroup);
  }
}
