import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { DominoEffect } from '../../../core/models/DominoEffect';
import { DominoEffectService } from '../../../services/domino-effect.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-domino-effect',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './domino-effect.html',
  styleUrls: ['./domino-effect.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DominoEffectComponent extends RiskPage<DominoEffectService, DominoEffect> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(DominoEffectService), 'DominoEffect', [
      { key: 'title', label: 'عنوان', kind: 'text' },
      { key: 'score', label: 'امتیاز', kind: 'number' },
      { key: 'ventureType', label: 'نوع ریسک سازمانی', kind: 'number' },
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
      title: [null, [Validators.required, Validators.maxLength(100)]],
      score: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      ventureType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
