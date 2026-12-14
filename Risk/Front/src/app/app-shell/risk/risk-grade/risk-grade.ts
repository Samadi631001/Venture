import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RiskGrade } from '../../../core/models/RiskGrade';
import { RiskGradeService } from '../../../services/risk-grade.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-risk-grade',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RiskGradeComponent extends RiskPage<RiskGradeService, RiskGrade> {
  constructor() {
    super(inject(RiskGradeService), 'RiskGrade', [
      {"key": "probabilityId", "label": "احتمال", "kind": "choice", "source": "Probability", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "riskSeverityId", "label": "شدت ریسک", "kind": "choice", "source": "RiskSeverity", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "consequenceId", "label": "پیامد", "kind": "choice", "source": "Consequence", "required": true, "min": -2147483648, "max": 2147483647}
    ]);
  }
}
