import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskStrategy } from '../../../core/models/RiskStrategy';
import { RiskStrategyService } from '../../../services/risk-strategy.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-risk-strategy',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskStrategyComponent extends RiskPage<RiskStrategyService, RiskStrategy> {
  constructor() {
    super(inject(RiskStrategyService), 'RiskStrategy', [
      {"key": "latinName", "label": "نام لاتین", "kind": "text", "limit": 4},
      {"key": "title", "label": "عنوان", "kind": "text", "required": true, "limit": 70},
      {"key": "qspmScore", "label": "امتیاز QSPM", "kind": "number", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
