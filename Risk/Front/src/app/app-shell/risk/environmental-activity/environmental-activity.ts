import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { EnvironmentalActivity } from '../../../core/models/EnvironmentalActivity';
import { EnvironmentalActivityService } from '../../../services/environmental-activity.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-environmental-activity',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalActivityComponent extends RiskPage<EnvironmentalActivityService, EnvironmentalActivity> {
  constructor() {
    super(inject(EnvironmentalActivityService), 'EnvironmentalActivity', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 150},
      {"key": "exception", "label": "استثنا", "kind": "boolean"},
      {"key": "processType", "label": "نوع فرایند", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
