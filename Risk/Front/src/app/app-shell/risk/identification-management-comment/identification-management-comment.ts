import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { IdentificationManagementComment } from '../../../core/models/IdentificationManagementComment';
import { IdentificationManagementCommentService } from '../../../services/identification-management-comment.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-identification-management-comment',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class IdentificationManagementCommentComponent extends RiskPage<IdentificationManagementCommentService, IdentificationManagementComment> {
  constructor() {
    super(inject(IdentificationManagementCommentService), 'IdentificationManagementComment', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 1000},
      {"key": "riskIdentificationId", "label": "شناسایی ریسک", "kind": "choice", "source": "RiskIdentification", "required": true, "min": -2147483648, "max": 2147483647}
    ]);
  }
}
