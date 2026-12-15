import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { Workflow } from '../../../core/models/Workflow';
import { WorkflowService } from '../../../services/workflow.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-workflow',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './workflow.html',
  styleUrls: ['./workflow.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class WorkflowComponent extends RiskPage<WorkflowService, Workflow> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(WorkflowService), 'Workflow', [
      { key: 'formDefinitionId', label: 'تعریف فرم‌ها', kind: 'choice', source: 'FormDefinition' },
      { key: 'masterId', label: 'شناسه سند', kind: 'number' },
      { key: 'detailId', label: 'شناسه جزئیات', kind: 'number' },
      { key: 'processStepId', label: 'مراحل فرایند', kind: 'choice', source: 'ProcessStep' },
      { key: 'date', label: 'تاریخ', kind: 'date', readonly: true },
      { key: 'time', label: 'ساعت', kind: 'text', readonly: true },
      { key: 'comment', label: 'توضیحات', kind: 'text' },
      { key: 'isRead', label: 'خوانده شده', kind: 'boolean', readonly: true },
      { key: 'sendType', label: 'نوع ارجاع', kind: 'number' },
      { key: 'receivedDate', label: 'تاریخ دریافت', kind: 'date', readonly: true },
      { key: 'receivedTime', label: 'ساعت دریافت', kind: 'text', readonly: true },
      { key: 'senderPositionGuid', label: 'سمت فرستنده', kind: 'position', readonly: true },
      { key: 'receiverPositionGuid', label: 'سمت گیرنده', kind: 'position' },
    ]);
    this.setupComponent();
    this.initializeForm();
  }

  private setupComponent(): void {
    const config = this.modalConfig();
    config.size = 'large';
    config.modalTitle = this.info.title;
    config.submitButtonLabel = 'ارسال';
    config.dualSave = false;
    this.modalConfig.set(config);
  }

  private initializeForm(): void {
    const formGroup = this.fb.group({
      guid: [''],
      revision: [0],
      formDefinitionId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      masterId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      detailId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      processStepId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      comment: [null, [Validators.maxLength(500)]],
      sendType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      receiverPositionGuid: [null, [Validators.required]],
    });
    this.form.set(formGroup);
  }
}
