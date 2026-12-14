import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VentureResponse } from '../../../core/models/VentureResponse';
import { VentureResponseService } from '../../../services/venture-response.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-response',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureResponseComponent extends RiskPage<VentureResponseService, VentureResponse> {
  constructor() {
    super(inject(VentureResponseService), 'VentureResponse', [
      {"key": "responseDescription", "label": "شرح پاسخ", "kind": "text", "required": true, "limit": 50},
      {"key": "responseType", "label": "نوع پاسخ", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
