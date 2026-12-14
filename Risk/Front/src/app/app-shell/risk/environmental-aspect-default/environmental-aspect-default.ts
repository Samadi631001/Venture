import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { EnvironmentalAspectDefault } from '../../../core/models/EnvironmentalAspectDefault';
import { EnvironmentalAspectDefaultService } from '../../../services/environmental-aspect-default.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-environmental-aspect-default',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalAspectDefaultComponent extends RiskPage<EnvironmentalAspectDefaultService, EnvironmentalAspectDefault> {
  constructor() {
    super(inject(EnvironmentalAspectDefaultService), 'EnvironmentalAspectDefault', [
      {"key": "value", "label": "مقدار", "kind": "decimal"},
      {"key": "startDate", "label": "سال شروع", "kind": "text", "limit": 4},
      {"key": "endDate", "label": "سال پایان", "kind": "text", "limit": 4},
      {"key": "series", "label": "سری", "kind": "text", "limit": 100}
    ]);
  }
}
