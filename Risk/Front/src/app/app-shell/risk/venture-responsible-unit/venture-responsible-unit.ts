import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VentureResponsibleUnit } from '../../../core/models/VentureResponsibleUnit';
import { VentureResponsibleUnitService } from '../../../services/venture-responsible-unit.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-responsible-unit',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureResponsibleUnitComponent extends RiskPage<VentureResponsibleUnitService, VentureResponsibleUnit> {
  constructor() {
    super(inject(VentureResponsibleUnitService), 'VentureResponsibleUnit', [
      {"key": "ventureResponsibilityId", "label": "مسئولیت سمت", "kind": "choice", "source": "VentureResponsibility", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "unitGuid", "label": "واحد سازمانی", "kind": "unit", "required": true}
    ]);
  }
}
