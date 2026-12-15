import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { EnvironmentalEffectLink } from '../../../core/models/EnvironmentalEffectLink';
import { EnvironmentalEffectLinkService } from '../../../services/environmental-effect-link.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-environmental-effect-link',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule],
  templateUrl: './environmental-effect-link.html',
  styleUrls: ['./environmental-effect-link.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalEffectLinkComponent extends RiskPage<EnvironmentalEffectLinkService, EnvironmentalEffectLink> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(EnvironmentalEffectLinkService), 'EnvironmentalEffectLink', [
      { key: 'tableValueId', label: 'شناسه مقدار', kind: 'number' },
      { key: 'environmentalAssessmentDetailId', label: 'جزئیات ارزیابی محیط زیست', kind: 'choice', source: 'EnvironmentalAssessmentDetail' },
      { key: 'type', label: 'نوع', kind: 'number' },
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
      tableValueId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      environmentalAssessmentDetailId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      type: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
