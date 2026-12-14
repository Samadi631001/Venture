import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { IdentificationControlComment } from '../../../core/models/IdentificationControlComment';
import { IdentificationControlCommentService } from '../../../services/identification-control-comment.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-identification-control-comment',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class IdentificationControlCommentComponent extends RiskPage<IdentificationControlCommentService, IdentificationControlComment> {
  constructor() {
    super(inject(IdentificationControlCommentService), 'IdentificationControlComment', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 1000},
      {"key": "riskIdentificationId", "label": "شناسایی ریسک", "kind": "choice", "source": "RiskIdentification", "required": true, "min": -2147483648, "max": 2147483647}
    ]);
  }
}
