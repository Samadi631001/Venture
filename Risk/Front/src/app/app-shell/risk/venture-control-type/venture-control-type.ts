import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VentureControlType } from '../../../core/models/VentureControlType';
import { VentureControlTypeService } from '../../../services/venture-control-type.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-control-type',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureControlTypeComponent extends RiskPage<VentureControlTypeService, VentureControlType> {
  constructor() {
    super(inject(VentureControlTypeService), 'VentureControlType', [
      {"key": "controlDescription", "label": "شرح اقدام", "kind": "text", "required": true, "limit": 20}
    ]);
  }
}
