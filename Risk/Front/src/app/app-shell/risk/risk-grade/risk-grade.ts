import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { RiskGrade } from '../../../core/models/RiskGrade';
import { RiskGradeService } from '../../../services/risk-grade.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-risk-grade',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule],
  templateUrl: './risk-grade.html',
  styleUrls: ['./risk-grade.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskGradeComponent extends RiskPage<RiskGradeService, RiskGrade> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(RiskGradeService), 'RiskGrade', [
      { key: 'probabilityId', label: 'احتمال', kind: 'choice', source: 'Probability' },
      { key: 'riskSeverityId', label: 'شدت ریسک', kind: 'choice', source: 'RiskSeverity' },
      { key: 'consequenceId', label: 'پیامد', kind: 'choice', source: 'Consequence' },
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
      probabilityId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      riskSeverityId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      consequenceId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
