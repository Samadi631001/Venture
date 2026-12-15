import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { EnvironmentalAssessmentDetail } from '../../../core/models/EnvironmentalAssessmentDetail';
import { EnvironmentalAssessmentDetailService } from '../../../services/environmental-assessment-detail.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-environmental-assessment-detail',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './environmental-assessment-detail.html',
  styleUrls: ['./environmental-assessment-detail.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalAssessmentDetailComponent extends RiskPage<EnvironmentalAssessmentDetailService, EnvironmentalAssessmentDetail> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(EnvironmentalAssessmentDetailService), 'EnvironmentalAssessmentDetail', [
      { key: 'environmentalAssessmentId', label: 'ارزیابی زیست‌محیطی', kind: 'choice', source: 'EnvironmentalAssessment' },
      { key: 'environmentalActivityId', label: 'فعالیت‌های زیست‌محیطی', kind: 'choice', source: 'EnvironmentalActivity' },
      { key: 'physicalScore', label: 'امتیاز فیزیکی', kind: 'decimal' },
      { key: 'physicalId', label: 'شناسه فیزیکی', kind: 'number' },
      { key: 'dischargeScore', label: 'امتیاز انتشار', kind: 'decimal' },
      { key: 'dischargeId', label: 'شناسه انتشار', kind: 'number' },
      { key: 'toxicityScore', label: 'امتیاز سمیت', kind: 'decimal' },
      { key: 'toxicityId', label: 'شناسه سمیت', kind: 'number' },
      { key: 'controlScore', label: 'امتیاز کنترل', kind: 'decimal' },
      { key: 'controlId', label: 'شناسه کنترل', kind: 'number' },
      { key: 'degreeScore', label: 'امتیاز درجه', kind: 'decimal' },
      { key: 'degreeId', label: 'شناسه درجه', kind: 'number' },
      { key: 'sensitivityScore', label: 'امتیاز حساسیت', kind: 'decimal' },
      { key: 'sensitivityId', label: 'شناسه حساسیت', kind: 'number' },
      { key: 'lifeCycleScore', label: 'امتیاز چرخه عمر', kind: 'decimal' },
      { key: 'lifeCycleId', label: 'شناسه چرخه عمر', kind: 'number' },
      { key: 'legalRequirementScore', label: 'امتیاز الزام قانونی', kind: 'decimal' },
      { key: 'legalRequirementId', label: 'شناسه الزام قانونی', kind: 'number' },
      { key: 'resourceWasteScore', label: 'امتیاز اتلاف منابع', kind: 'decimal' },
      { key: 'resourceWasteId', label: 'شناسه اتلاف منابع', kind: 'number' },
      { key: 'quantity', label: 'مقدار', kind: 'number' },
      { key: 'probabilityScore', label: 'امتیاز احتمال', kind: 'number' },
      { key: 'probabilityId', label: 'شناسه احتمال', kind: 'number' },
      { key: 'detectionScore', label: 'امتیاز تشخیص', kind: 'decimal' },
      { key: 'detectabilityId', label: 'شناسه تشخیص‌پذیری', kind: 'number' },
      { key: 'controlCoefficient', label: 'ضریب کنترل', kind: 'decimal' },
      { key: 'coefficientId', label: 'شناسه ضریب', kind: 'number' },
      { key: 'actions', label: 'اقدامات', kind: 'text' },
      { key: 'isNormal', label: 'عادی', kind: 'boolean' },
      { key: 'isAbnormal', label: 'غیرعادی', kind: 'boolean' },
      { key: 'isEmergency', label: 'اضطراری', kind: 'boolean' },
      { key: 'dangerType', label: 'نوع خطر', kind: 'text' },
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
      environmentalAssessmentId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      environmentalActivityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      physicalScore: [null],
      physicalId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      dischargeScore: [null],
      dischargeId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      toxicityScore: [null],
      toxicityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      controlScore: [null],
      controlId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      degreeScore: [null],
      degreeId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      sensitivityScore: [null],
      sensitivityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      lifeCycleScore: [null],
      lifeCycleId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      legalRequirementScore: [null],
      legalRequirementId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      resourceWasteScore: [null],
      resourceWasteId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      quantity: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      probabilityScore: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      probabilityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      detectionScore: [null],
      detectabilityId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      controlCoefficient: [null],
      coefficientId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      actions: [null],
      isNormal: [null],
      isAbnormal: [null],
      isEmergency: [null],
      dangerType: [null, [Validators.maxLength(50)]],
    });
    this.form.set(formGroup);
  }
}
