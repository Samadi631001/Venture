import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { EnvironmentalTemplateActivity } from '../../../core/models/EnvironmentalTemplateActivity';
import { EnvironmentalTemplateActivityService } from '../../../services/environmental-template-activity.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-environmental-template-activity',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule],
  templateUrl: './environmental-template-activity.html',
  styleUrls: ['./environmental-template-activity.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalTemplateActivityComponent extends RiskPage<EnvironmentalTemplateActivityService, EnvironmentalTemplateActivity> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(EnvironmentalTemplateActivityService), 'EnvironmentalTemplateActivity', [
      { key: 'environmentalActivityId', label: 'فعالیت‌های زیست‌محیطی', kind: 'choice', source: 'EnvironmentalActivity' },
      { key: 'environmentalTemplateUnitId', label: 'الگوی واحدها', kind: 'choice', source: 'EnvironmentalTemplateUnit' },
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
      environmentalActivityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      environmentalTemplateUnitId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      unitGuid: [null],
    });
    this.form.set(formGroup);
  }
}
