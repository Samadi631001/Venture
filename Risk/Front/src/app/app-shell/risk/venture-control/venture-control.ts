import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { VentureControl } from '../../../core/models/VentureControl';
import { VentureControlService } from '../../../services/venture-control.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-control',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './venture-control.html',
  styleUrls: ['./venture-control.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureControlComponent extends RiskPage<VentureControlService, VentureControl> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureControlService), 'VentureControl', [
      { key: 'jobHazardId', label: 'مخاطره شغلی', kind: 'choice', source: 'JobHazard' },
      { key: 'environmentalAssessmentDetailId', label: 'جزئیات جنبه و اثر', kind: 'choice', source: 'EnvironmentalAssessmentDetail' },
      { key: 'ventureId', label: 'ریسک‌های سازمانی', kind: 'choice', source: 'Venture' },
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'comment', label: 'توضیحات', kind: 'text' },
      { key: 'ventureControlStatusId', label: 'وضعیت اقدام', kind: 'choice', source: 'VentureControlStatus' },
      { key: 'number', label: 'شماره', kind: 'text' },
      { key: 'controlStatusDescription', label: 'شرح وضعیت اقدام', kind: 'text' },
      { key: 'creationDate', label: 'تاریخ ایجاد', kind: 'date' },
      { key: 'ventureControlTypeId', label: 'نوع اقدام', kind: 'choice', source: 'VentureControlType' },
      { key: 'ventureRelationList', label: 'روابط ریسک', kind: 'text' },
      { key: 'duplicatedId', label: 'شناسه تکراری', kind: 'number' },
      { key: 'actionDate', label: 'تاریخ اقدام', kind: 'date' },
      { key: 'formDefinitionId', label: 'تعریف فرم‌ها', kind: 'choice', source: 'FormDefinition' },
      { key: 'leadUnitGuid', label: 'واحد پیگیر', kind: 'unit' },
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
      jobHazardId: [null],
      environmentalAssessmentDetailId: [null],
      ventureId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      description: [null, [Validators.maxLength(200)]],
      comment: [null, [Validators.maxLength(2000)]],
      ventureControlStatusId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      number: [null, [Validators.maxLength(20)]],
      controlStatusDescription: [null, [Validators.maxLength(300)]],
      creationDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      ventureControlTypeId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      ventureRelationList: [null, [Validators.maxLength(300)]],
      duplicatedId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      actionDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      formDefinitionId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      leadUnitGuid: [null],
    });
    this.form.set(formGroup);
  }
}
