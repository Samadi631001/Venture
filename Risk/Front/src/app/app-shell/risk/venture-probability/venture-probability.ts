import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VentureProbability } from '../../../core/models/VentureProbability';
import { VentureProbabilityService } from '../../../services/venture-probability.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-probability',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureProbabilityComponent extends RiskPage<VentureProbabilityService, VentureProbability> {
  constructor() {
    super(inject(VentureProbabilityService), 'VentureProbability', [
      {"key": "probabilityDescription", "label": "شرح احتمال", "kind": "text", "required": true, "limit": 100},
      {"key": "probabilityNumber", "label": "عدد احتمال", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "ventureColumnId", "label": "ستون‌های ارزیابی", "kind": "choice", "source": "VentureColumn", "min": -2147483648, "max": 2147483647},
      {"key": "ventureType", "label": "نوع ریسک سازمانی", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
