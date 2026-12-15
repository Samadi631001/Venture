import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { VentureResponsibleUnit } from '../../../core/models/VentureResponsibleUnit';
import { VentureResponsibleUnitService } from '../../../services/venture-responsible-unit.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-responsible-unit',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule],
  templateUrl: './venture-responsible-unit.html',
  styleUrls: ['./venture-responsible-unit.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureResponsibleUnitComponent extends RiskPage<VentureResponsibleUnitService, VentureResponsibleUnit> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureResponsibleUnitService), 'VentureResponsibleUnit', [
      { key: 'ventureResponsibilityId', label: 'مسئولیت سمت', kind: 'choice', source: 'VentureResponsibility' },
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
      ventureResponsibilityId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      unitGuid: [null, [Validators.required]],
    });
    this.form.set(formGroup);
  }
}
