import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VentureControl } from '../../../core/models/VentureControl';
import { VentureControlService } from '../../../services/venture-control.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-control',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureControlComponent extends RiskPage<VentureControlService, VentureControl> {
  constructor() {
    super(inject(VentureControlService), 'VentureControl', [
      {"key": "jobHazardId", "label": "مخاطره شغلی", "kind": "choice", "source": "JobHazard"},
      {"key": "environmentalAssessmentDetailId", "label": "جزئیات جنبه و اثر", "kind": "choice", "source": "EnvironmentalAssessmentDetail"},
      {"key": "ventureId", "label": "ریسک‌های سازمانی", "kind": "choice", "source": "Venture", "min": -2147483648, "max": 2147483647},
      {"key": "description", "label": "شرح", "kind": "text", "limit": 200},
      {"key": "comment", "label": "توضیحات", "kind": "text", "limit": 2000},
      {"key": "ventureControlStatusId", "label": "وضعیت اقدام", "kind": "choice", "source": "VentureControlStatus", "min": -2147483648, "max": 2147483647},
      {"key": "number", "label": "شماره", "kind": "text", "limit": 20},
      {"key": "controlStatusDescription", "label": "شرح وضعیت اقدام", "kind": "text", "limit": 300},
      {"key": "creationDate", "label": "تاریخ ایجاد", "kind": "date", "limit": 10},
      {"key": "ventureControlTypeId", "label": "نوع اقدام", "kind": "choice", "source": "VentureControlType", "min": -2147483648, "max": 2147483647},
      {"key": "ventureRelationList", "label": "روابط ریسک", "kind": "text", "limit": 300},
      {"key": "duplicatedId", "label": "شناسه تکراری", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "actionDate", "label": "تاریخ اقدام", "kind": "date", "limit": 10},
      {"key": "formDefinitionId", "label": "تعریف فرم‌ها", "kind": "choice", "source": "FormDefinition", "min": -2147483648, "max": 2147483647},
      {"key": "leadUnitGuid", "label": "واحد پیگیر", "kind": "unit"}
    ]);
  }
}
