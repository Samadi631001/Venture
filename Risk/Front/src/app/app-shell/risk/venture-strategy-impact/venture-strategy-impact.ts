import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { VentureStrategyImpact } from '../../../core/models/VentureStrategyImpact';
import { VentureStrategyImpactService } from '../../../services/venture-strategy-impact.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-strategy-impact',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule],
  templateUrl: './venture-strategy-impact.html',
  styleUrls: ['./venture-strategy-impact.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureStrategyImpactComponent extends RiskPage<VentureStrategyImpactService, VentureStrategyImpact> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureStrategyImpactService), 'VentureStrategyImpact', [
      { key: 'ventureId', label: 'ریسک‌های سازمانی', kind: 'choice', source: 'Venture' },
      { key: 'riskStrategyId', label: 'راهبردهای ریسک', kind: 'choice', source: 'RiskStrategy' },
      { key: 'strategyImpactItemId', label: 'معیارهای اثرگذاری', kind: 'choice', source: 'StrategyImpactItem' },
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
      ventureId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      riskStrategyId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      strategyImpactItemId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
