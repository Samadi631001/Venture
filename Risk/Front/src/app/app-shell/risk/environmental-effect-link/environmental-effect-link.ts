import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { EnvironmentalEffectLink } from '../../../core/models/EnvironmentalEffectLink';
import { EnvironmentalEffectLinkService } from '../../../services/environmental-effect-link.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-environmental-effect-link',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalEffectLinkComponent extends RiskPage<EnvironmentalEffectLinkService, EnvironmentalEffectLink> {
  constructor() {
    super(inject(EnvironmentalEffectLinkService), 'EnvironmentalEffectLink', [
      {"key": "tableValueId", "label": "شناسه مقدار", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "environmentalAssessmentDetailId", "label": "جزئیات ارزیابی محیط زیست", "kind": "choice", "source": "EnvironmentalAssessmentDetail", "min": -2147483648, "max": 2147483647},
      {"key": "type", "label": "نوع", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
