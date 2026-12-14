import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VentureAnalysis } from '../../../core/models/VentureAnalysis';
import { VentureAnalysisService } from '../../../services/venture-analysis.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-analysis',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureAnalysisComponent extends RiskPage<VentureAnalysisService, VentureAnalysis> {
  constructor() {
    super(inject(VentureAnalysisService), 'VentureAnalysis', [
      {"key": "ventureId", "label": "ریسک‌های سازمانی", "kind": "choice", "source": "Venture", "required": true, "min": -2147483648, "max": 2147483647},
      {"key": "creationDate", "label": "تاریخ ایجاد", "kind": "date", "limit": 10},
      {"key": "ventureProbabilityId", "label": "احتمال ریسک سازمانی", "kind": "choice", "source": "VentureProbability", "min": -2147483648, "max": 2147483647},
      {"key": "intensityId", "label": "شدت", "kind": "choice", "source": "Intensity", "min": -2147483648, "max": 2147483647},
      {"key": "compatibilityId", "label": "سازگاری", "kind": "choice", "source": "Compatibility", "min": -2147483648, "max": 2147483647},
      {"key": "complexityId", "label": "پیچیدگی", "kind": "choice", "source": "Complexity", "min": -2147483648, "max": 2147483647},
      {"key": "urgencyId", "label": "فوریت", "kind": "choice", "source": "Urgency", "min": -2147483648, "max": 2147483647},
      {"key": "durationId", "label": "مدت اثر", "kind": "choice", "source": "Duration", "min": -2147483648, "max": 2147483647},
      {"key": "impactId", "label": "اثرگذاری", "kind": "choice", "source": "Impact", "min": -2147483648, "max": 2147483647},
      {"key": "venturePeriodId", "label": "دوره‌های ارزیابی", "kind": "choice", "source": "VenturePeriod", "min": -2147483648, "max": 2147483647},
      {"key": "processStepId", "label": "مراحل فرایند", "kind": "choice", "source": "ProcessStep", "min": -2147483648, "max": 2147483647},
      {"key": "processPeriodId", "label": "دوره‌های فرایند", "kind": "choice", "source": "ProcessPeriod", "min": -2147483648, "max": 2147483647},
      {"key": "sendType", "label": "نوع ارجاع", "kind": "number", "min": -32768, "max": 32767},
      {"key": "impactScopeId", "label": "دامنه اثر", "kind": "choice", "source": "ImpactScope", "min": -2147483648, "max": 2147483647},
      {"key": "dominoEffectId", "label": "اثر دومینویی", "kind": "choice", "source": "DominoEffect", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
