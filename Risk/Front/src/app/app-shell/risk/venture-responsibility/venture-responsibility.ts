import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { VentureResponsibility } from '../../../core/models/VentureResponsibility';
import { VentureResponsibilityService } from '../../../services/venture-responsibility.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-responsibility',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule],
  templateUrl: './venture-responsibility.html',
  styleUrls: ['./venture-responsibility.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureResponsibilityComponent extends RiskPage<VentureResponsibilityService, VentureResponsibility> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureResponsibilityService), 'VentureResponsibility', [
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
    });
    this.form.set(formGroup);
  }
}
