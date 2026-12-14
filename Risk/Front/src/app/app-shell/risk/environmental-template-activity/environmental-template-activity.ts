import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { EnvironmentalTemplateActivity } from '../../../core/models/EnvironmentalTemplateActivity';
import { EnvironmentalTemplateActivityService } from '../../../services/environmental-template-activity.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-environmental-template-activity',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalTemplateActivityComponent extends RiskPage<EnvironmentalTemplateActivityService, EnvironmentalTemplateActivity> {
  constructor() {
    super(inject(EnvironmentalTemplateActivityService), 'EnvironmentalTemplateActivity', [
      {"key": "environmentalActivityId", "label": "فعالیت‌های زیست‌محیطی", "kind": "choice", "source": "EnvironmentalActivity", "min": -2147483648, "max": 2147483647},
      {"key": "environmentalTemplateUnitId", "label": "الگوی واحدها", "kind": "choice", "source": "EnvironmentalTemplateUnit", "min": -2147483648, "max": 2147483647},
      {"key": "unitGuid", "label": "واحد سازمانی", "kind": "unit"}
    ]);
  }
}
