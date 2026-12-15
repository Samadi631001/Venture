import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { RiskStrategy } from '../../../core/models/RiskStrategy';
import { RiskStrategyService } from '../../../services/risk-strategy.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-risk-strategy',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './risk-strategy.html',
  styleUrls: ['./risk-strategy.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskStrategyComponent extends RiskPage<RiskStrategyService, RiskStrategy> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(RiskStrategyService), 'RiskStrategy', [
      { key: 'latinName', label: 'نام لاتین', kind: 'text' },
      { key: 'title', label: 'عنوان', kind: 'text' },
      { key: 'qspmScore', label: 'امتیاز QSPM', kind: 'number' },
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
      latinName: [null, [Validators.maxLength(4)]],
      title: [null, [Validators.required, Validators.maxLength(70)]],
      qspmScore: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
