import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { EnvironmentalTemplateUnit } from '../../../core/models/EnvironmentalTemplateUnit';
import { EnvironmentalTemplateUnitService } from '../../../services/environmental-template-unit.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-environmental-template-unit',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalTemplateUnitComponent extends RiskPage<EnvironmentalTemplateUnitService, EnvironmentalTemplateUnit> {
  constructor() {
    super(inject(EnvironmentalTemplateUnitService), 'EnvironmentalTemplateUnit', [
      {"key": "processType", "label": "نوع فرایند", "kind": "number", "required": true, "min": -32768, "max": 32767},
      {"key": "unitGuid", "label": "واحد سازمانی", "kind": "unit", "required": true}
    ]);
  }
}
