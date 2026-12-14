import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VentureStrategyImpact } from '../../../core/models/VentureStrategyImpact';
import { VentureStrategyImpactService } from '../../../services/venture-strategy-impact.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-strategy-impact',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureStrategyImpactComponent extends RiskPage<VentureStrategyImpactService, VentureStrategyImpact> {
  constructor() {
    super(inject(VentureStrategyImpactService), 'VentureStrategyImpact', [
      {"key": "ventureId", "label": "ریسک‌های سازمانی", "kind": "choice", "source": "Venture", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "riskStrategyId", "label": "راهبردهای ریسک", "kind": "choice", "source": "RiskStrategy", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "strategyImpactItemId", "label": "معیارهای اثرگذاری", "kind": "choice", "source": "StrategyImpactItem", "required": true, "min": -2147483648, "max": 2147483647}
    ]);
  }
}
