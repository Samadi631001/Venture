import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { EnvironmentalAspect } from '../../../core/models/EnvironmentalAspect';
import { EnvironmentalAspectService } from '../../../services/environmental-aspect.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-environmental-aspect',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalAspectComponent extends RiskPage<EnvironmentalAspectService, EnvironmentalAspect> {
  constructor() {
    super(inject(EnvironmentalAspectService), 'EnvironmentalAspect', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 150},
      {"key": "processType", "label": "نوع فرایند", "kind": "number", "required": true, "min": -32768, "max": 32767}
    ]);
  }
}
