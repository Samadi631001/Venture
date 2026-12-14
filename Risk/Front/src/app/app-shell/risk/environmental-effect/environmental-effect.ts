import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { EnvironmentalEffect } from '../../../core/models/EnvironmentalEffect';
import { EnvironmentalEffectService } from '../../../services/environmental-effect.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-environmental-effect',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalEffectComponent extends RiskPage<EnvironmentalEffectService, EnvironmentalEffect> {
  constructor() {
    super(inject(EnvironmentalEffectService), 'EnvironmentalEffect', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 150},
      {"key": "processType", "label": "نوع فرایند", "kind": "number", "required": true, "min": -32768, "max": 32767}
    ]);
  }
}
