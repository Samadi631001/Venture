import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { Approach } from '../../../core/models/Approach';
import { ApproachService } from '../../../services/approach.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-approach',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ApproachComponent extends RiskPage<ApproachService, Approach> {
  constructor() {
    super(inject(ApproachService), 'Approach', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 50},
      {"key": "processType", "label": "نوع فرایند", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
