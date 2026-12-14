import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { Compatibility } from '../../../core/models/Compatibility';
import { CompatibilityService } from '../../../services/compatibility.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-compatibility',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CompatibilityComponent extends RiskPage<CompatibilityService, Compatibility> {
  constructor() {
    super(inject(CompatibilityService), 'Compatibility', [
      {"key": "compatibilityDescription", "label": "شرح سازگاری", "kind": "text", "required": true, "limit": 100},
      {"key": "compatibilityNumber", "label": "عدد سازگاری", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "ventureColumnId", "label": "ستون‌های ارزیابی", "kind": "choice", "source": "VentureColumn", "min": -2147483648, "max": 2147483647},
      {"key": "ventureType", "label": "نوع ریسک سازمانی", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
