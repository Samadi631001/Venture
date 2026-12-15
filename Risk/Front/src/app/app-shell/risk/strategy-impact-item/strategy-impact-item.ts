import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { StrategyImpactItem } from '../../../core/models/StrategyImpactItem';
import { StrategyImpactItemService } from '../../../services/strategy-impact-item.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-strategy-impact-item',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './strategy-impact-item.html',
  styleUrls: ['./strategy-impact-item.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StrategyImpactItemComponent extends RiskPage<StrategyImpactItemService, StrategyImpactItem> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(StrategyImpactItemService), 'StrategyImpactItem', [
      { key: 'title', label: 'عنوان', kind: 'text' },
      { key: 'score', label: 'امتیاز', kind: 'number' },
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
      title: [null, [Validators.required, Validators.maxLength(50)]],
      score: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
