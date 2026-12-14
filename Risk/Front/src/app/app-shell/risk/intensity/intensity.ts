import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { Intensity } from '../../../core/models/Intensity';
import { IntensityService } from '../../../services/intensity.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-intensity',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class IntensityComponent extends RiskPage<IntensityService, Intensity> {
  constructor() {
    super(inject(IntensityService), 'Intensity', [
      {"key": "intensityFactor", "label": "ضریب شدت", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "intensityTitle", "label": "عنوان شدت", "kind": "text", "limit": 20},
      {"key": "intensityRange", "label": "بازه شدت", "kind": "text", "limit": 50},
      {"key": "ventureColumnId", "label": "ستون‌های ارزیابی", "kind": "choice", "source": "VentureColumn", "min": -2147483648, "max": 2147483647},
      {"key": "ventureType", "label": "نوع ریسک سازمانی", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
