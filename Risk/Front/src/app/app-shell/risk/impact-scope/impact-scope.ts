import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { ImpactScope } from '../../../core/models/ImpactScope';
import { ImpactScopeService } from '../../../services/impact-scope.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-impact-scope',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ImpactScopeComponent extends RiskPage<ImpactScopeService, ImpactScope> {
  constructor() {
    super(inject(ImpactScopeService), 'ImpactScope', [
      {"key": "title", "label": "عنوان", "kind": "text", "required": true, "limit": 50},
      {"key": "score", "label": "امتیاز", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "ventureType", "label": "نوع ریسک سازمانی", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
