import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { Workflow } from '../../../core/models/Workflow';
import { WorkflowService } from '../../../services/workflow.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-workflow',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class WorkflowComponent extends RiskPage<WorkflowService, Workflow> {
  constructor() {
    super(inject(WorkflowService), 'Workflow', [
      {"key": "formDefinitionId", "label": "تعریف فرم‌ها", "kind": "choice", "source": "FormDefinition", "min": -2147483648, "max": 2147483647},
      {"key": "masterId", "label": "شناسه سند", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "detailId", "label": "شناسه جزئیات", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "processStepId", "label": "مراحل فرایند", "kind": "choice", "source": "ProcessStep", "min": -2147483648, "max": 2147483647},
      {"key": "date", "label": "تاریخ", "kind": "date", "readonly": true},
      {"key": "time", "label": "ساعت", "kind": "text", "readonly": true},
      {"key": "comment", "label": "توضیحات", "kind": "text", "limit": 500},
      {"key": "isRead", "label": "خوانده شده", "kind": "boolean", "readonly": true},
      {"key": "sendType", "label": "نوع ارجاع", "kind": "number", "min": -32768, "max": 32767},
      {"key": "receivedDate", "label": "تاریخ دریافت", "kind": "date", "readonly": true},
      {"key": "receivedTime", "label": "ساعت دریافت", "kind": "text", "readonly": true},
      {"key": "senderPositionGuid", "label": "سمت فرستنده", "kind": "position", "readonly": true},
      {"key": "receiverPositionGuid", "label": "سمت گیرنده", "kind": "position", "required": true}
    ]);
  }
}
