import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { Complexity } from '../../../core/models/Complexity';
import { ComplexityService } from '../../../services/complexity.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-complexity',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ComplexityComponent extends RiskPage<ComplexityService, Complexity> {
  constructor() {
    super(inject(ComplexityService), 'Complexity', [
      {"key": "complexityDescription", "label": "شرح پیچیدگی", "kind": "text", "required": true, "limit": 100},
      {"key": "complexityNumber", "label": "عدد پیچیدگی", "kind": "number", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
