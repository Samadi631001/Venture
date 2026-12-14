import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { EnvironmentalTemplateAspect } from '../../../core/models/EnvironmentalTemplateAspect';
import { EnvironmentalTemplateAspectService } from '../../../services/environmental-template-aspect.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-environmental-template-aspect',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalTemplateAspectComponent extends RiskPage<EnvironmentalTemplateAspectService, EnvironmentalTemplateAspect> {
  constructor() {
    super(inject(EnvironmentalTemplateAspectService), 'EnvironmentalTemplateAspect', [
      {"key": "tableId", "label": "شناسه جدول", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "environmentalTemplateActivityId", "label": "الگوی فعالیت‌ها", "kind": "choice", "source": "EnvironmentalTemplateActivity", "min": -2147483648, "max": 2147483647},
      {"key": "processType", "label": "نوع فرایند", "kind": "number", "min": 0, "max": 255}
    ]);
  }
}
