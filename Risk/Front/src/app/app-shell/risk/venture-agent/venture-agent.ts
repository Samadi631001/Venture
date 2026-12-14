import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VentureAgent } from '../../../core/models/VentureAgent';
import { VentureAgentService } from '../../../services/venture-agent.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-agent',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureAgentComponent extends RiskPage<VentureAgentService, VentureAgent> {
  constructor() {
    super(inject(VentureAgentService), 'VentureAgent', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 1000},
      {"key": "ventureId", "label": "ریسک‌های سازمانی", "kind": "choice", "source": "Venture", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "agentRiskTypeInsideId", "label": "نوع عامل ریسک", "kind": "choice", "source": "InternalRiskType", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
