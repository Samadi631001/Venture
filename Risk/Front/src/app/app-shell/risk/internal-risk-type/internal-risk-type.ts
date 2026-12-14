import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { InternalRiskType } from '../../../core/models/InternalRiskType';
import { InternalRiskTypeService } from '../../../services/internal-risk-type.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-internal-risk-type',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class InternalRiskTypeComponent extends RiskPage<InternalRiskTypeService, InternalRiskType> {
  constructor() {
    super(inject(InternalRiskTypeService), 'InternalRiskType', [
      {"key": "description", "label": "شرح", "kind": "text", "limit": 50},
      {"key": "type", "label": "نوع", "kind": "number", "min": -32768, "max": 32767},
      {"key": "riskGroupName", "label": "نام گروه ریسک", "kind": "text", "limit": 40},
      {"key": "comment1", "label": "توضیحات اول", "kind": "text", "limit": 1000},
      {"key": "comment2", "label": "توضیحات دوم", "kind": "text", "limit": 1000}
    ]);
  }
}
