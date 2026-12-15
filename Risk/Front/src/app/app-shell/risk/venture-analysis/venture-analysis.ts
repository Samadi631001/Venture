import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { VentureAnalysis } from '../../../core/models/VentureAnalysis';
import { VentureAnalysisService } from '../../../services/venture-analysis.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-analysis',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule],
  templateUrl: './venture-analysis.html',
  styleUrls: ['./venture-analysis.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureAnalysisComponent extends RiskPage<VentureAnalysisService, VentureAnalysis> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureAnalysisService), 'VentureAnalysis', [
      { key: 'ventureId', label: 'ریسک‌های سازمانی', kind: 'choice', source: 'Venture' },
      { key: 'creationDate', label: 'تاریخ ایجاد', kind: 'date' },
      { key: 'ventureProbabilityId', label: 'احتمال ریسک سازمانی', kind: 'choice', source: 'VentureProbability' },
      { key: 'intensityId', label: 'شدت', kind: 'choice', source: 'Intensity' },
      { key: 'compatibilityId', label: 'سازگاری', kind: 'choice', source: 'Compatibility' },
      { key: 'complexityId', label: 'پیچیدگی', kind: 'choice', source: 'Complexity' },
      { key: 'urgencyId', label: 'فوریت', kind: 'choice', source: 'Urgency' },
      { key: 'durationId', label: 'مدت اثر', kind: 'choice', source: 'Duration' },
      { key: 'impactId', label: 'اثرگذاری', kind: 'choice', source: 'Impact' },
      { key: 'venturePeriodId', label: 'دوره‌های ارزیابی', kind: 'choice', source: 'VenturePeriod' },
      { key: 'processStepId', label: 'مراحل فرایند', kind: 'choice', source: 'ProcessStep' },
      { key: 'processPeriodId', label: 'دوره‌های فرایند', kind: 'choice', source: 'ProcessPeriod' },
      { key: 'sendType', label: 'نوع ارجاع', kind: 'number' },
      { key: 'impactScopeId', label: 'دامنه اثر', kind: 'choice', source: 'ImpactScope' },
      { key: 'dominoEffectId', label: 'اثر دومینویی', kind: 'choice', source: 'DominoEffect' },
    ]);
    this.setupComponent();
    this.initializeForm();
  }

  private setupComponent(): void {
    const config = this.modalConfig();
    config.size = 'large';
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
      creationDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      ventureProbabilityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      intensityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      compatibilityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      complexityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      urgencyId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      durationId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      impactId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      venturePeriodId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      processStepId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      processPeriodId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      sendType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      impactScopeId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      dominoEffectId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
