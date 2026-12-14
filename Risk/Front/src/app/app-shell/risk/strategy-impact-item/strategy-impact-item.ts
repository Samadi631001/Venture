import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { StrategyImpactItem } from '../../../core/models/StrategyImpactItem';
import { StrategyImpactItemService } from '../../../services/strategy-impact-item.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-strategy-impact-item',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StrategyImpactItemComponent extends RiskPage<StrategyImpactItemService, StrategyImpactItem> {
  constructor() {
    super(inject(StrategyImpactItemService), 'StrategyImpactItem', [
      {"key": "title", "label": "عنوان", "kind": "text", "required": true, "limit": 50},
      {"key": "score", "label": "امتیاز", "kind": "number", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
