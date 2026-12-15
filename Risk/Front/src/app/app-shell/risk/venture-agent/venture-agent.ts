import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { VentureAgent } from '../../../core/models/VentureAgent';
import { VentureAgentService } from '../../../services/venture-agent.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-agent',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './venture-agent.html',
  styleUrls: ['./venture-agent.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureAgentComponent extends RiskPage<VentureAgentService, VentureAgent> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureAgentService), 'VentureAgent', [
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'ventureId', label: 'ریسک‌های سازمانی', kind: 'choice', source: 'Venture' },
      { key: 'agentRiskTypeInsideId', label: 'نوع عامل ریسک', kind: 'choice', source: 'InternalRiskType' },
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
      ventureId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      agentRiskTypeInsideId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
