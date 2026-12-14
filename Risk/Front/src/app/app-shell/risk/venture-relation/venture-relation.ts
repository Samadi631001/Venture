import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VentureRelation } from '../../../core/models/VentureRelation';
import { VentureRelationService } from '../../../services/venture-relation.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-relation',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureRelationComponent extends RiskPage<VentureRelationService, VentureRelation> {
  constructor() {
    super(inject(VentureRelationService), 'VentureRelation', [
      {"key": "relationName", "label": "عنوان رابطه", "kind": "text", "required": true, "limit": 50},
      {"key": "unitGuid", "label": "واحد سازمانی", "kind": "unit"}
    ]);
  }
}
