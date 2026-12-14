import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VenturePeriod } from '../../../core/models/VenturePeriod';
import { VenturePeriodService } from '../../../services/venture-period.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-period',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VenturePeriodComponent extends RiskPage<VenturePeriodService, VenturePeriod> {
  constructor() {
    super(inject(VenturePeriodService), 'VenturePeriod', [
      {"key": "startDate", "label": "تاریخ شروع", "kind": "date", "limit": 10},
      {"key": "endDate", "label": "تاریخ پایان", "kind": "date", "limit": 10},
      {"key": "closePeriod", "label": "بسته بودن دوره", "kind": "boolean"},
      {"key": "periodDescription", "label": "شرح دوره", "kind": "text", "limit": 100},
      {"key": "isVisible", "label": "نمایش", "kind": "boolean"},
      {"key": "relatedId", "label": "شناسه مرتبط", "kind": "number", "min": -2147483648, "max": 2147483647}
    ]);
  }
}
