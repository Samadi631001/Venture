import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { Impact } from '../../../core/models/Impact';
import { ImpactService } from '../../../services/impact.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-impact',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ImpactComponent extends RiskPage<ImpactService, Impact> {
  constructor() {
    super(inject(ImpactService), 'Impact', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 50}
    ]);
  }
}
