import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VenturePositiveFactor } from '../../../core/models/VenturePositiveFactor';
import { VenturePositiveFactorService } from '../../../services/venture-positive-factor.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-positive-factor',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VenturePositiveFactorComponent extends RiskPage<VenturePositiveFactorService, VenturePositiveFactor> {
  constructor() {
    super(inject(VenturePositiveFactorService), 'VenturePositiveFactor', [
      {"key": "ventureId", "label": "ریسک‌های سازمانی", "kind": "choice", "source": "Venture", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "description", "label": "شرح", "kind": "text", "limit": 1000},
      {"key": "venturePtype", "label": "نوع عامل مثبت", "kind": "number", "min": -32768, "max": 32767},
      {"key": "creationDate", "label": "تاریخ ایجاد", "kind": "date", "limit": 10},
      {"key": "positiveRiskTypeInsideId", "label": "نوع ریسک مثبت", "kind": "choice", "source": "InternalRiskType", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
