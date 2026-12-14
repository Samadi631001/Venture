import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { Urgency } from '../../../core/models/Urgency';
import { UrgencyService } from '../../../services/urgency.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-urgency',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UrgencyComponent extends RiskPage<UrgencyService, Urgency> {
  constructor() {
    super(inject(UrgencyService), 'Urgency', [
      {"key": "urgencyDescription", "label": "شرح فوریت", "kind": "text", "required": true, "limit": 100},
      {"key": "urgencyNumber", "label": "عدد فوریت", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "ventureType", "label": "نوع ریسک سازمانی", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
