import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { EnvironmentalTemplateAspect } from '../../../core/models/EnvironmentalTemplateAspect';
import { EnvironmentalTemplateAspectService } from '../../../services/environmental-template-aspect.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-environmental-template-aspect',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule],
  templateUrl: './environmental-template-aspect.html',
  styleUrls: ['./environmental-template-aspect.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalTemplateAspectComponent extends RiskPage<EnvironmentalTemplateAspectService, EnvironmentalTemplateAspect> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(EnvironmentalTemplateAspectService), 'EnvironmentalTemplateAspect', [
      { key: 'tableId', label: 'شناسه جدول', kind: 'number' },
      { key: 'environmentalTemplateActivityId', label: 'الگوی فعالیت‌ها', kind: 'choice', source: 'EnvironmentalTemplateActivity' },
      { key: 'processType', label: 'نوع فرایند', kind: 'number' },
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
      tableId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      environmentalTemplateActivityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      processType: [null, [Validators.min(0), Validators.max(255), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
