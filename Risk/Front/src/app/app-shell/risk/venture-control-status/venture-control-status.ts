import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VentureControlStatus } from '../../../core/models/VentureControlStatus';
import { VentureControlStatusService } from '../../../services/venture-control-status.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-control-status',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureControlStatusComponent extends RiskPage<VentureControlStatusService, VentureControlStatus> {
  constructor() {
    super(inject(VentureControlStatusService), 'VentureControlStatus', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 50}
    ]);
  }
}
